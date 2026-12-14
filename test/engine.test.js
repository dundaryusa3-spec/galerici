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

test('otomatik Clio siparişi vadesinde teslim edilir ve tek satış kaydı oluşturur',()=>{
  const g=game(), order=G.activeOrders(g.s)[0];
  g.run('borrow',{kind:'standard',amount:120000,term:4});
  g.run('inspect',{car:2,check:'şanzıman'});
  g.run('evidence',{car:2});
  g.run('negotiate',{car:2,last:true});
  g.run('buy',{car:2});
  const id=g.s.inventory[0].id;
  assert.ok(G.matchesOrder(g.s.inventory[0],order));
  assert.throws(()=>g.run('deliverOrder',{id,order:order.id}),/onarımı/);
  g.run('repair',{id,plan:'Standart',shop:'express'});
  g.days(1);
  const sale=g.run('deliverOrder',{id,order:order.id});
  g.retry(sale);g.restore();
  assert.equal(g.s.sales.length,1);
  assert.equal(g.s.sales[0].price,order.budget);
  assert.equal(g.s.orderResults[order.id].car,2);
  assert.throws(()=>g.run('deliverOrder',{id,order:order.id}),/uygun/);
  g.days(4);
  assert.ok(!G.activeOrders(g.s).some(o=>o.id===order.id));
});
test('ihbar masrafı tek alınır ve geciken ziyarette araç bulunmaz',()=>{
  const g=game(), tip=G.tips[0], car=G.listings[tip.car-1];
  assert.equal(G.visibleListing(g.s,car),false);
  const visit=g.run('visitTip',{id:tip.id});
  g.retry(visit);
  assert.equal(g.s.cash,285000-tip.fee);
  assert.equal(G.visibleListing(g.s,car),true);
  assert.equal(g.s.threads[car.id].spent,tip.fee);
  g.days(5);
  assert.equal(G.visibleListing(g.s,car),false);
  const late=game();
  late.days(4);
  late.run('visitTip',{id:tip.id});
  assert.equal(late.s.tipResults[tip.id].found,false);
  assert.throws(()=>late.run('buy',{car:car.id}),/satışta değil/);
});
test('servis garantisi tekrar arızada onarım kapsamını korur',()=>{
  function run(shop){
    const g=game();
    g.run('borrow',{kind:'standard',amount:120000,term:4});
    g.run('buy',{car:2});
    const id=g.s.inventory[0].id;
    g.run('repair',{id,plan:'Standart',shop});
    g.days(g.s.inventory[0].repair.due-g.s.day+4);
    return g.s.inventory[0];
  }
  assert.equal(run('local').quality,.82);
  assert.equal(run('guaranteed').quality,1);
  assert.ok(run('local').repairs<run('guaranteed').repairs);
});
test('stok baskısı, ücretsiz fiyat kırma ve ihalede tek tahsilat',()=>{
  const g=game();
  g.run('negotiate',{car:1,last:true});
  g.run('buy',{car:1});
  const id=g.s.inventory[0].id;
  g.run('list',{id,amount:337000,package:'Temel',disclosed:true});
  g.days(8);
  assert.ok(G.stockPressure(g.s,g.s.inventory[0]).discount>0);
  const cash=g.s.cash;
  g.run('revisePrice',{id,amount:320000});
  assert.equal(g.s.cash,cash);
  const q=G.stockAuctionQuote(g.s,g.s.inventory[0]);
  g.run('stockAuction',{id,amount:Math.floor(q.guide*.9)});
  g.days(1);
  const close=g.run('day');
  const proceeds=g.s.cash;
  g.retry(close);g.restore();
  assert.equal(g.s.cash,proceeds);
  assert.equal(g.s.sales.length,1);
  assert.ok(g.s.stockAuctions[0].sold);
});
test('karşılaştırma gizli kusuru göstermez ve normal piyasada 48 araç bulunur',()=>{
  const g=game();
  assert.equal(G.listings.filter(c=>G.visibleListing(g.s,c)).length,48);
  const car=G.listings[1], unknown=G.comparisonQuote(g.s,car);
  assert.equal(unknown.confirmed,false);
  assert.equal(unknown.repair[0],0);
  g.run('inspect',{car:car.id,check:'şanzıman'});
  const known=G.comparisonQuote(g.s,car);
  assert.equal(known.confirmed,true);
  assert.equal(known.repair[0],car.cost);
});

test('elektrik kesintisi oyun günüyle açılır ve hızlı müdahale bir kez tahsil edilir',()=>{
  const g=game();
  assert.equal(G.activeIncidents(g.s).length,0);
  g.days(1);
  const [incident]=G.activeIncidents(g.s);
  assert.equal(incident.key,'power');
  assert.equal(incident.deadline,4);
  const option=G.incidentOption(g.s,incident,'self');
  const command=g.run('incident',{id:incident.id,choice:'self'});
  g.retry(command);
  g.restore();
  assert.equal(g.s.cash+g.s.checking,305000-option.cost);
  assert.equal(g.s.incidents[0].outcome,'self');
  assert.equal(G.totals(g.s).expenses,option.cost);
  assert.equal(G.activeIncidents(g.s).length,0);
});
test('çalışana devretme işe almayı gerektirir ve sonraki gün tamamlanır',()=>{
  const g=game();
  g.days(1);
  const [incident]=G.activeIncidents(g.s);
  assert.match(G.incidentOption(g.s,incident,'delegate').blocked,/çalışan/i);
  assert.throws(()=>g.run('incident',{id:incident.id,choice:'delegate'}),/çalışan/i);
  g.s.rep=43;
  g.run('hire');
  g.run('incident',{id:incident.id,choice:'delegate'});
  g.restore();
  const [assigned]=G.activeIncidents(g.s);
  assert.equal(assigned.status,'delegated');
  assert.equal(assigned.due,3);
  assert.ok(G.upcoming(g.s).some(x=>x.day===3&&x.label.includes('çalışan teslimi')));
  const cash=g.s.cash+g.s.checking;
  g.days(1);
  assert.equal(g.s.incidents[0].outcome,'delegate');
  assert.equal(g.s.cash+g.s.checking,cash);
});
test('bekleme geri alınabilir, süresi dolan sel masrafı ve tamir gecikmesi kalıcıdır',()=>{
  const g=game();
  g.run('negotiate',{car:1,last:true});
  g.run('buy',{car:1});
  g.days(1);
  const [power]=G.activeIncidents(g.s);
  g.run('incident',{id:power.id,choice:'wait'});
  assert.equal(G.activeIncidents(g.s)[0].status,'waiting');
  g.run('incident',{id:power.id,choice:'self'});
  g.days(3);
  const [flood]=G.activeIncidents(g.s);
  assert.equal(flood.key,'flood');
  g.run('transfer',{direction:'out',amount:12000});
  const id=g.s.inventory[0].id;
  g.run('repair',{id,plan:'Standart'});
  const due=g.s.inventory[0].repair.due;
  g.run('incident',{id:flood.id,choice:'wait'});
  g.days(2);
  assert.equal(g.s.incidents.find(i=>i.id===flood.id).outcome,'wait');
  assert.equal(g.s.inventory[0].repair.due,due+1);
  assert.equal(g.s.ledger.filter(x=>x.label==='Depoyu su bastı · olay sonucu').length,1);
  g.restore();g.days(1);
  assert.equal(G.activeIncidents(g.s)[0].key,'intruder');
});
test('olay sistemi eski kaydı korur ve bekleme getirilerini oyun günlerine sınırlar',()=>{
  const legacy=G.initial();
  delete legacy.incidents;
  delete legacy.incidentEffects;
  delete legacy.incidentIndex;
  delete legacy.nextIncidentDay;
  legacy.day=35;
  const next=G.step(legacy,{key:'resume-old',rev:0,type:'day'});
  assert.equal(next.day,36);
  assert.equal(next.cash,legacy.cash);
  assert.equal(G.activeIncidents(next)[0].key,'power');
  const g=game();
  g.days(3);
  assert.equal(G.incidentSummary(g.s),-4);
  g.days(1);
  assert.equal(G.incidentSummary(g.s),0);
});
