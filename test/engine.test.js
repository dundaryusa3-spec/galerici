'use strict';
const {test}=require('node:test');
const assert=require('node:assert/strict');
const G=require('../Web/engine');
function game() {
  let snapshot=G.initial(), serial=0;
  return {
    get s(){return snapshot},
    run(type,extra={}){const a={type,rev:snapshot.rev,key:'op'+(++serial),...extra};snapshot=G.step(snapshot,a);return a},
    retry(a){snapshot=G.step(snapshot,a)},
    restore(){snapshot=JSON.parse(JSON.stringify(snapshot))},
    days(n){for(let i=0;i<n;i++)this.run('day')}
  };
}
test('kredi, ekspertiz, pazarlık, alış, tamir, ilan, satış ve borç kapama',()=>{
  const g=game();
  g.run('borrow',{kind:'standard',amount:120000,term:4});
  g.run('ask',{car:1,question:'why'});
  g.run('inspect',{car:1,check:'full'});
  g.run('negotiate',{car:1,amount:270000});
  g.run('evidence',{car:1});
  g.run('negotiate',{car:1,last:true});
  const buy=g.run('buy',{car:1}), cashAfterBuy=g.s.cash;
  g.retry(buy);assert.equal(g.s.cash,cashAfterBuy);
  const {id}=g.s.inventory[0];
  g.run('repair',{id,plan:'Standart'});
  g.days(3);
  g.run('list',{id,amount:346000,package:'Standart',description:'Boya işlemi kaydı var.',disclosed:true});
  g.days(1);
  const [buyer]=g.s.inventory[0].offers;
  const sell=g.run('sell',{id,offer:buyer.id});
  g.retry(sell);assert.equal(g.s.sales.length,1);
  g.run('pay',{id:g.s.loans[0].id,all:true});
  assert.equal(g.s.inventory.length,0);
  assert.equal(g.s.loans.length,0);
  assert.ok(g.s.sales[0].profit>0);
  assert.equal(G.totals(g.s).net,g.s.sales[0].profit-1440);
});
test('gizli şanzıman arızası doğrulanır ve satış zarar getirir',()=>{
  const g=game();
  g.run('borrow',{kind:'standard',amount:120000,term:4});
  g.run('ask',{car:2,question:'service'});
  g.run('inspect',{car:2,check:'boya'});
  assert.equal(g.s.threads[2].reports[0].finding,null);
  g.run('inspect',{car:2,check:'şanzıman'});
  assert.ok(G.contradiction(G.listings[1],g.s.threads[2]));
  g.run('buy',{car:2});
  const {id}=g.s.inventory[0];
  g.run('repair',{id,plan:'Standart'});
  g.days(3);
  g.run('list',{id,amount:300000,package:'Standart',disclosed:true});
  g.days(1);
  g.run('sell',{id,offer:g.s.inventory[0].offers[0].id});
  assert.ok(g.s.sales[0].profit<0);
});
test('erken kapama tasarrufu, transfer ve mevduat muhasebesi',()=>{
  const g=game();
  const transfer=g.run('transfer',{direction:'in',amount:15000});
  g.retry(transfer);assert.equal(g.s.checking,35000);
  g.run('deposit',{amount:10000,days:7});
  assert.equal(G.totals(g.s).net,0);
  const borrow=g.run('borrow',{kind:'standard',amount:100000,term:4});
  g.retry(borrow);assert.equal(g.s.loans.length,1);
  const l=g.s.loans[0], quote=G.early(l,g.s.day);
  assert.ok(quote.saving>0);assert.equal(quote.amount,100000);
  g.run('pay',{id:l.id,all:true});
  assert.equal(G.totals(g.s).net,-1200);
  assert.equal(g.s.loans.length,0);
});
test('ödenemeyen taksit ek süre, gecikme, düşük limit ve yapılandırma oluşturur',()=>{
  const g=game();
  g.run('borrow',{kind:'standard',amount:100000,term:2});
  g.run('buy',{car:1});
  g.run('transfer',{direction:'in',amount:70000});
  g.run('deposit',{amount:90000,days:28});
  const l=g.s.loans[0], score=g.s.score;
  g.days(7);
  assert.equal(g.s.loans[0].late,undefined);
  assert.ok(g.s.notices.some(n=>n.message.includes('ek süren')));
  g.days(2);
  assert.ok(g.s.loans[0].late);assert.ok(g.s.loans[0].penalty>0);
  assert.ok(g.s.score<score);
  assert.match(G.quote(g.s,'standard',1000,2).rejection,/Gecikmiş/);
  g.run('restructure',{id:l.id});
  assert.equal(g.s.loans[0].schedule[0].due,g.s.day+7);
});
test('ihale tahsilatı tek sefer ve stok, kredi, takvim, teklifler yeniden açılışta korunur',()=>{
  const g=game();
  g.run('borrow',{kind:'standard',amount:30000,term:2});
  g.run('bid',{id:'a1',amount:270000});
  g.days(1);const end=g.run('day'), cash=g.s.cash;
  g.retry(end);assert.equal(g.s.cash,cash);
  assert.equal(g.s.inventory.length,1);assert.equal(g.s.auctionHistory.a1.price,252000);
  g.run('list',{id:g.s.inventory[0].id,amount:345000,package:'Temel',disclosed:true});
  g.days(1);
  const before=structuredClone(g.s), calendar=G.upcoming(g.s);
  g.restore();assert.deepEqual(g.s,before);assert.deepEqual(G.upcoming(g.s),calendar);
  assert.ok(g.s.inventory[0].offers.length);
});
test('stok kredisi satışta kapanır ve açıklanmamış hasar şikâyete yol açar',()=>{
  const g=game();
  g.run('borrow',{kind:'standard',amount:100000,term:4});g.run('buy',{car:1});
  const {id}=g.s.inventory[0];
  g.run('borrow',{kind:'stock',amount:65000,term:4,vehicle:id});
  g.run('list',{id,amount:320000,package:'Temel',disclosed:false});
  g.days(1);
  g.run('sell',{id,offer:g.s.inventory[0].offers[0].id});
  assert.ok(g.s.loans.every(l=>l.vehicle!==id));
  assert.equal(g.s.sales[0].financing,520);
  const rep=g.s.rep;
  g.days(2);
  assert.ok(g.s.rep<rep);
});

test('kaporta şeması kontrol edilmemiş parçaları saklar ve durumları ayırır',()=>{
  const g=game(), car=G.listings[5];
  g.run('inspect',{car:car.id,check:'şasi'});
  assert.deepEqual(G.bodyCondition(car,g.s.threads[car.id].reports),{});
  g.run('inspect',{car:car.id,check:'boya'});
  const body=G.bodyCondition(car,g.s.threads[car.id].reports);
  assert.equal(Object.keys(body).length,13);
  assert.equal(body.fenderLeft,'replaced');
  assert.equal(body.bumperFront,'painted');
  assert.equal(body.roof,'clear');
  g.restore();
  assert.deepEqual(G.bodyCondition(car,g.s.threads[car.id].reports),body);
});
