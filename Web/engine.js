(function () {
'use strict';
const rows = [
['Volkswagen','Golf',2017,128000,305000,'İstanbul','Hatchback','Bireysel',335000,'boya',8000],
['Renault','Clio',2019,86000,274000,'Bursa','Hatchback','Filo',295000,'şanzıman',76000],
['Seat','Ibiza',2018,95000,285000,'İzmir','Hatchback','Bireysel',320000,'boya',11000],
['Fiat','Egea',2020,112000,310000,'Ankara','Sedan','Filo',338000,'motor',29000],
['Honda','Civic',2016,145000,396000,'İstanbul','Sedan','Galerici',430000,'boya',14000],
['Dacia','Duster',2018,121000,405000,'Bursa','SUV','Bireysel',447000,'şasi',46000],
['Nissan','Qashqai',2017,155000,425000,'İzmir','SUV','Galerici',463000,'şanzıman',53000],
['Ford','Focus',2018,119000,344000,'Ankara','Hatchback','Filo',375000,'km',25000],
['Toyota','Corolla',2019,73000,379000,'İstanbul','Sedan','Bireysel',429000,'boya',7000],
['Hyundai','Tucson',2018,123500,495000,'Bursa','SUV','Galerici',535000,'motor',41000],
['BMW','320i',2016,157000,585000,'İzmir','Sedan','Bireysel',645000,'hasar',52000],
['Škoda','Octavia',2019,109000,389000,'Ankara','Sedan','Filo',427000,'motor',18000],
['Peugeot','Partner',2020,125000,298000,'İstanbul','Ticari','Filo',342000,'boya',10000],
['Ford','Ranger',2017,166000,610000,'Bursa','Ticari','Galerici',655000,'şasi',61000],
['Kia','Stonic',2020,76000,368000,'İzmir','SUV','Bireysel',402000,'motor',21000],
['Hyundai','i10',2021,64000,249000,'Ankara','Hatchback','Bireysel',279000,'boya',6000]
];
const listings = rows.map(([brand,model,year,km,price,region,segment,seller,value,issue,cost],i)=>({
  id:i+1,brand,model,year,km,price,region,segment,seller,value,issue,cost,age:1+(i*3)%19,
  known:i!==1 && ['boya','hasar','şasi'].includes(issue),
  description:i===1?'Bakımları yapıldı. Soğukken bazen geç vites değiştiriyor. Filo yenilemesi nedeniyle satılık.':
    seller==='Filo'?'Filo yenilemesi nedeniyle satılık. Bakım evrakları mevcut.':
    seller==='Galerici'?'Takasla geldi. Araç randevuyla görülebilir.':
    i%2?'Yeni araç aldım. Ciddi alıcıyla fiyatı konuşabiliriz.':'Araç aktif kullanılıyor. Evraklar hazır, satışa engel yok.'
}));
const premiumRows = [
  ['Volvo','XC60',2020,83000,710000,'İstanbul','Premium','Galerici',770000,'motor',42000,15],
  ['Mercedes-Benz','C 200',2019,98000,684000,'Ankara','Premium','Bireysel',748000,'boya',14000,11],
  ['Audi','A4',2020,86000,696000,'İzmir','Premium','Filo',765000,'şanzıman',39000,7]
];
for(const [brand,model,year,km,price,region,segment,seller,value,issue,cost,photo] of premiumRows){
  listings.push({id:listings.length+1,brand,model,year,km,price,region,segment,seller,value,issue,cost,photo,known:issue==='boya',
    age:2,unlock:49,description:'Premium segment. Servis kayıtları randevuda incelenebilir.'});
}
const checks = {motor:'Motor',şanzıman:'Şanzıman',boya:'Boya',km:'Kilometre',şasi:'Şasi',hasar:'Hasar kaydı',sürüş:'Test sürüşü raporu'};
const bodyPanels = {
  bumperFront:'Ön tampon', fenderLeft:'Sol ön çamurluk', hood:'Kaput', fenderRight:'Sağ ön çamurluk',
  doorFrontLeft:'Sol ön kapı', roof:'Tavan', doorFrontRight:'Sağ ön kapı',
  doorRearLeft:'Sol arka kapı', trunk:'Bagaj kapağı', doorRearRight:'Sağ arka kapı',
  quarterLeft:'Sol arka çamurluk', bumperRear:'Arka tampon', quarterRight:'Sağ arka çamurluk'
};
function bodyCondition(car, reports) {
  if (!reports.some(report=>report.mode==='boya')) return {};
  const parts=Object.fromEntries(Object.keys(bodyPanels).map(key=>[key,'clear']));
  if (car.issue==='boya') {
    const painted=['doorFrontLeft','hood','fenderRight','quarterLeft'];
    parts[painted[car.id%painted.length]]='painted';
  }
  if (car.issue==='şasi') {
    parts.fenderLeft='replaced';
    parts.bumperFront='painted';
  }
  if (car.issue==='hasar') {
    parts.trunk='replaced';
    parts.quarterRight='painted';
  }
  return parts;
}
const questions = {why:'Neden satıyorsun?',damage:'Ağır hasar var mı?',service:'Bakım kayıtları duruyor mu?'};
const auctions = [{id:'a1',car:13,start:216000,reserve:252000,due:3},{id:'a2',car:7,start:285000,reserve:346000,due:5}];
const packages = {Temel:0,Standart:3000,Premium:6500};
const repairPlans = {Ekonomik:[.72,2,.65],Standart:[1,3,1],Kaliteli:[1.26,4,1]};
const dayLabel = day => new Date(Date.UTC(2026,10,2+day-1)).toLocaleDateString('tr-TR',{timeZone:'UTC',day:'numeric',month:'long'});
const round = Math.round;
const initial = () => ({version:1,rev:0,day:1,cash:285000,checking:20000,deposits:[],loans:[],score:54,rep:40,paid:0,capacity:3,
  inventory:[],sales:[],removed:[],threads:{},ledger:[],bids:{},auctionHistory:{},notices:[],ops:[],staff:false,lean:false,theme:'dark',appearance:1});
const fail = message => {throw new Error(message)};
function integer(n){ if(!Number.isSafeInteger(n)||n<=0) fail('Geçerli bir tutar gir.'); return n }
function held(s){return Object.values(s.bids).reduce((n,b)=>n+b.max,0)}
function liquid(s){return s.cash+s.checking-held(s)}
function entry(s,label,amount=0,expense=0,revenue=0,vehicle=null){
  s.ledger.unshift({day:s.day,label,amount:amount||0,expense,revenue,vehicle});
}
function debit(s,n){ if(s.cash-held(s)<n) fail('Kasadaki kullanılabilir tutar yetersiz.'); s.cash-=n }
function payout(s,n){
  if(liquid(s)<n) fail('Kasa ve vadesiz bakiye yetersiz.');
  const fromChecking=Math.min(s.checking,n);
  s.checking-=fromChecking; s.cash-=n-fromChecking;
}
function market(car,day){
  const w=Math.floor((day-1)/7);
  const delta=car.segment==='SUV'?Math.min(w,5)*.03:car.segment==='Ticari'?(w%3-1)*.02:(w%4)*.008;
  return round(car.value*(1+delta));
}
function thread(s,id){return s.threads[id] ||= {chat:[],reports:[],trust:100,offers:[],counter:null,evidence:false,spent:0}}
function purchase(s,c,price,source,ref){
  if(c.unlock && s.rep<c.unlock) fail('Bu segment için '+c.unlock+' itibar gerekli.');
  if(s.inventory.length>=s.capacity) fail('Galeride boş yer yok.');
  debit(s,price);
  const t=source==='İlan'?thread(s,c.id):null;
  const id=ref || 'v'+(s.sales.length+s.inventory.length+1);
  s.inventory.push({id,car:c.id,price,inspection:t?.spent||0,known:Boolean(c.known||t?.reports.some(r=>r.finding===c.issue)||source==='İhale'),day:s.day,repairs:0,quality:0,listingFee:0,offers:[],source});
  if(source==='İlan') s.removed.push(c.id);
  entry(s,c.brand+' '+c.model+' alışı',-price,0,0,id);
}
function quote(s,type,amount,term,vehicle){
  const v=s.inventory.find(x=>x.id===vehicle);
  const debt=s.loans.reduce((n,l)=>n+l.principal,0);
  const turnover=s.sales.filter(x=>s.day-x.day<=28).reduce((n,x)=>n+x.price,0);
  const overdue=s.loans.some(l=>l.late);
  const base=round(104000+s.rep*700+s.score*650+s.paid*2500+Math.min(turnover*.085,75000)-debt*.85);
  const limit=Math.max(0, Math.min(type==='stock'?(v?round(v.price*.6):0):Infinity,
    type==='overdraft'?round(base*.27):Infinity,base));
  const rate=(type==='stock'?.008:type==='overdraft'?.024:.014)+Math.max(0,65-s.score)*.00015;
  const periods=type==='overdraft'?1:term;
  const interval=type==='overdraft'?3:7;
  const fee=round(amount*(type==='stock'?.008:.012));
  const schedule=Array.from({length:periods},(_,i)=>{
    const start=amount-Math.floor(amount*i/periods), end=amount-Math.floor(amount*(i+1)/periods);
    return {due:s.day+(i+1)*interval,principal:start-end,interest:round(start*rate)};
  });
  const total=schedule.reduce((n,x)=>n+x.principal+x.interest,fee);
  const rejection=overdue?'Gecikmiş taksit var.':s.score<30?'Kredi notu 30’un altında.':type==='stock'&&(!v||s.loans.some(l=>l.vehicle===vehicle))?'Uygun, teminatsız stok aracı seç.':amount>limit?'Talep güncel limiti aşıyor.':null;
  return {limit,rate,fee,schedule,total,rejection};
}
function early(l,day){
  const next=l.schedule[0];
  const interest=next && day>=next.due ? next.interest : 0;
  return {interest,amount:l.principal+interest+(l.penalty||0),saving:l.schedule.reduce((n,x)=>n+x.interest,0)-interest};
}
function pay(s,l,all=false,fromSale=false){
  const line=l.schedule[0], q=all?early(l,s.day):{interest:line.interest,amount:line.principal+line.interest+(l.penalty||0)};
  if(fromSale) debit(s,q.amount);
  else payout(s,q.amount);
  entry(s,all?'Erken kredi kapama':'Kredi taksiti',-q.amount,q.interest+(l.penalty||0),0,l.vehicle);
  l.principal-=all?l.principal:line.principal;
  l.schedule.shift(); l.penalty=0; l.late=false;
  s.paid++; s.score=Math.min(100,s.score+2);
  if(!l.principal) s.loans=s.loans.filter(x=>x.id!==l.id);
}
function offerBuyer(s,v){
  const c=listings[v.car-1], a=v.ad;
  if(!a||v.repair||v.offers.length>=3) return;
  const elapsed=s.day-a.day;
  if(elapsed<1) return;
  const fair=market(c,s.day)-round(c.cost*(1-v.quality))-(['hasar','şasi','km'].includes(c.issue)?round(c.value*.06):0);
  const audience=a.package==='Premium'?1.04:a.package==='Standart'?1.01:.97;
  const ceiling=round(fair*audience*(1+Math.min(elapsed,8)*.004));
  if(a.ask>ceiling*1.32 && elapsed<6) return;
  if(v.offers.some(o=>o.day===s.day)) return;
  v.offers.push({id:'o'+s.day,day:s.day,price:Math.min(a.ask,ceiling),name:['Deniz','Mert','Ece'][v.offers.length]});
}
function upcoming(s){
  const date=s.day+7-s.day%7;
  return [
    {day:date,label:'Galeri kirası',amount:s.lean?4800:7500},
    ...(s.staff?[{day:date,label:'Çalışan maaşı',amount:4500}]:[]),
    ...s.loans.flatMap(l=>l.schedule.map((x,i)=>({day:x.due,label:'Banka taksiti',amount:x.principal+x.interest+(i===0?(l.penalty||0):0)}))),
    ...s.inventory.filter(v=>v.repair).map(v=>({day:v.repair.due,label:'Tamir teslimi · '+listings[v.car-1].model,amount:0})),
    ...s.deposits.map(d=>({day:d.due,label:'Mevduat vadesi',amount:0})),
    ...auctions.filter(a=>!s.auctionHistory[a.id]).map(a=>({day:a.due,label:'İhale kapanışı',amount:0}))
  ].sort((a,b)=>a.day-b.day);
}
function advance(s){
  s.day++;
  const notify=m=>s.notices.unshift({day:s.day,message:m});
  for(const d of [...s.deposits]){
    if(d.due>s.day) continue;
    s.checking+=d.amount+d.interest; s.deposits=s.deposits.filter(x=>x!==d);
    entry(s,'Vadeli mevduat getirisi',d.amount+d.interest,0,d.interest);
  }
  for(const a of auctions){
    if(a.due!==s.day || s.auctionHistory[a.id]) continue;
    const b=s.bids[a.id]; delete s.bids[a.id];
    const won=Boolean(b && b.max>=a.reserve && s.inventory.length<s.capacity);
    s.auctionHistory[a.id]={won,price:won?a.reserve:0,day:s.day,history:b?.history||[],closing:a.reserve};
    if(won) purchase(s,listings[a.car-1],a.reserve,'İhale','v-'+a.id);
    notify(won?'İhale kazanıldı, araç stoka alındı.':'İhale kapandı. Tahsilat yapılmadı.');
  }
  for(const l of [...s.loans]){
    const x=l.schedule[0];
    if(x.due>s.day) continue;
    if(l.auto && liquid(s)>=x.principal+x.interest+(l.penalty||0)){pay(s,l);continue}
    if(s.day===x.due) notify('Banka taksiti bugün vadeli. Ödemek için 2 gün ek süren var.');
    if(s.day>=x.due+2 && !l.late){
      l.late=true; l.penalty=round((x.principal+x.interest)*.04); s.score=Math.max(0,s.score-12);
      notify('Ek süre doldu. Gecikme bedeli eklendi ve kredi notun düştü.');
    }
  }
  for(const v of s.inventory){
    if(v.repair?.due===s.day){v.quality=Math.max(v.quality,v.repair.quality);v.repair=null;notify('Tamir tamamlandı · '+listings[v.car-1].model);}
    offerBuyer(s,v);
  }
  if(s.day%7===0){
    const cost=(s.lean?4800:7500)+(s.staff?4500:0);
    const paid=Math.min(cost,liquid(s));
    payout(s,paid); entry(s,'Kira ve maaş',-paid,cost);
    s.overhead=(s.overhead||0)+cost-paid;
    if(paid<cost) notify('İşletme giderinin kalan kısmı borç olarak kaydedildi.');
  }
  for(const sale of s.sales){
    if(sale.complaint!==s.day) continue;
    s.rep=Math.max(0,s.rep-12);
    const cost=12000, paid=Math.min(cost,liquid(s));
    payout(s,paid); s.overhead=(s.overhead||0)+cost-paid;
    sale.profit-=cost; entry(s,'Satış sonrası müşteri telafisi',-paid,0,0,sale.id);
    notify('Açıklanmayan kusur için şikâyet geldi. İtibar düştü ve telafi masrafı oluştu.');
  }
}
function step(current,a){
  if(!a.key || a.rev!==current.rev || current.ops.includes(a.key)) return current;
  const s=structuredClone(current);
  const c=listings[a.car-1], v=s.inventory.find(x=>x.id===a.id), l=s.loans.find(x=>x.id===a.id);
  switch(a.type){
    case 'theme': s.theme=s.theme==='light'?'dark':'light'; break;
    case 'day': advance(s);break;
    case 'transfer': {
      const n=integer(a.amount);
      if(a.direction==='in'){debit(s,n);s.checking+=n}else{if(s.checking<n)fail('Vadesiz bakiye yetersiz.');s.checking-=n;s.cash+=n}
      entry(s,a.direction==='in'?'Kasadan vadesize':'Vadesizden kasaya',a.direction==='in'?-n:n);break;
    }
    case 'deposit': {
      const n=integer(a.amount);if(![7,14,28].includes(a.days)||s.checking<n)fail('Vade veya vadesiz bakiye uygun değil.');
      s.checking-=n;s.deposits.push({id:a.key,amount:n,due:s.day+a.days,interest:round(n*a.days*.00065)});
      entry(s,'Vadeli mevduat açılışı',-n);break;
    }
    case 'withdraw': {
      const d=s.deposits.find(x=>x.id===a.id);if(!d) fail('Mevduat bulunamadı.');
      s.checking+=d.amount;s.deposits=s.deposits.filter(x=>x!==d);entry(s,'Vadeli mevduat erken çekim',d.amount);break;
    }
    case 'borrow': {
      const n=integer(a.amount);if(!['standard','stock','overdraft'].includes(a.kind)||![2,4,6].includes(a.term))fail('Kredi seçimi geçersiz.');
      const q=quote(s,a.kind,n,a.term,a.vehicle);if(q.rejection)fail(q.rejection);
      s.cash+=n-q.fee;
      s.loans.push({id:a.key,kind:a.kind,principal:n,schedule:q.schedule,auto:true,vehicle:a.kind==='stock'?a.vehicle:null});
      entry(s,'Kredi kullanımı',n-q.fee,q.fee,0,a.kind==='stock'?a.vehicle:null);break;
    }
    case 'auto': if(!l)fail('Kredi bulunamadı.');l.auto=!l.auto;break;
    case 'pay': if(!l)fail('Kredi bulunamadı.');pay(s,l,a.all);break;
    case 'restructure': {
      if(!l?.late || l.restructured)fail('Bu kredi yapılandırmaya uygun değil.');
      l.schedule=l.schedule.map((x,i)=>({...x,due:s.day+7*(i+1),interest:x.interest+round(l.principal*.006)}));
      l.restructured=true;l.late=false;entry(s,'Kredi yeniden yapılandırıldı');break;
    }
    case 'overhead': {const n=s.overhead||0;if(!n)fail('Açık işletme borcu yok.');payout(s,n);s.overhead=0;entry(s,'İşletme borcu ödemesi',-n);break;}
    case 'lean': if(s.lean)fail('Giderler zaten kısıldı.');s.lean=true;break;
    case 'ask': {
      if(!c||s.removed.includes(c.id)||!questions[a.question])fail('İlan veya soru geçersiz.');
      const t=thread(s,c.id);
      if(t.chat.some(x=>x.question===a.question))fail('Bu soruyu zaten sordun.');
      const answer={why:c.seller==='Filo'?'Filoyu yeniliyoruz.':c.seller==='Galerici'?'Takastan geldi.':'Satışı bu hafta bitirmek istiyorum.',
        damage:c.issue==='şasi'&&c.seller==='Bireysel'?'Ağır hasar yok, şasi temiz.':c.issue==='hasar'?'Hasar kaydı var.':'Bildiğim kadarıyla ağır hasar yok.',
        service:c.id===2?'Tüm bakımlar kayıtlı, şanzımanda sorun yok.':c.seller==='Filo'?'Servis kayıtları mevcut.':'Bazı faturalar elimde.'}[a.question];
      t.chat.push({question:a.question,answer});break;
    }
    case 'inspect': {
      if(!c||s.removed.includes(c.id))fail('İlan satışta değil.');
      const t=thread(s,c.id), modes=a.check==='full'?Object.keys(checks).slice(0,6):[a.check];
      const fresh=modes.filter(m=>checks[m]&&!t.reports.some(r=>r.mode===m));
      if(!fresh.length)fail('Bu kontrol zaten yapıldı.');
      const cost=inspectionPrice(s,a.check);debit(s,cost);t.spent+=cost;
      for(const mode of fresh)t.reports.push({mode,finding:mode===c.issue||mode==='sürüş'&&['motor','şanzıman'].includes(c.issue)?c.issue:null,
        note:mode==='sürüş'?'Frenleme, titreşim ve vites geçişleri raporlandı.':null});
      entry(s,'Ekspertiz · '+c.model,-cost,cost,0,'inspection-'+c.id);break;
    }
    case 'evidence': {
      if(!c||s.removed.includes(c.id))fail('İlan satışta değil.');
      const t=thread(s,c.id);if(t.evidence||!t.reports.some(r=>r.finding))fail('Pazarlık için doğrulanmış kusur gerekli.');
      t.evidence=true;t.trust=Math.min(100,t.trust+12);t.counter=null;break;
    }
    case 'negotiate': {
      if(!c||s.removed.includes(c.id))fail('İlan satışta değil.');
      const t=thread(s,c.id), floor=minimum(c,t);
      if(t.trust<30)fail('Satıcı görüşmeyi kapattı.');
      if(a.last){t.counter=floor;t.reply='Satıcının son fiyatı';break}
      const amount=integer(a.amount);
      if(t.offers.includes(amount))fail('Bu teklifi zaten gönderdin.');
      t.offers.push(amount);
      if(amount<floor*.83){t.trust-=32;t.counter=null;t.reply='Satıcı teklifi reddetti.';}
      else {t.counter=amount>=floor?Math.min(amount,c.price):Math.min(c.price,round(floor+(floor-amount)*.28));t.reply=amount>=floor?'Satıcı teklifini kabul etti.':'Satıcı karşı teklif verdi.';}
      break;
    }
    case 'buy': {
      if(!c||s.removed.includes(c.id)||thread(s,c.id).trust<30)fail('İlan satışta değil.');
      purchase(s,c,thread(s,c.id).counter||c.price,'İlan');break;
    }
    case 'bid': {
      const lot=auctions.find(x=>x.id===a.id), n=integer(a.amount);
      if(!lot||s.day>=lot.due||n<lot.start)fail('İhale kapalı veya maksimum teklif düşük.');
      if(s.cash-held(s)+(s.bids[lot.id]?.max||0)<n)fail('Maksimum teklif için kasa yetersiz.');
      const old=s.bids[lot.id];s.bids[lot.id]={max:n,history:[...(old?.history||[]),{day:s.day,max:n}]};break;
    }
    case 'repair': {
      if(!v||v.repair||v.quality>=1||!repairPlans[a.plan])fail('Bu araca şu anda tamir emri açılamıyor.');
      const [cost,days,quality]=repairPrice(v,a.plan);if(quality<=v.quality)fail('Bu seçenek mevcut onarım kapsamını artırmıyor.');debit(s,cost);v.repairs+=cost;v.known=true;
      v.repair={plan:a.plan,due:s.day+days,quality};entry(s,'Onarım · '+listings[v.car-1].model,-cost,0,0,v.id);break;
    }
    case 'list': {
      if(!v||!Object.hasOwn(packages,a.package))fail('Araç veya paket geçersiz.');
      const price=integer(a.amount), fee=listingPrice(s,a.package);
      debit(s,fee);v.listingFee+=fee;v.offers=[];
      v.ad={ask:price,package:a.package,description:String(a.description||'').slice(0,500),disclosed:Boolean(a.disclosed),day:s.day};
      entry(s,'İlan paketi',-fee,0,0,v.id);break;
    }
    case 'counterBuyer': {
      const o=v?.offers.find(x=>x.id===a.offer), price=integer(a.amount);
      if(!o||o.countered)fail('Bu teklif için karşı teklif hakkı kullanıldı.');
      o.countered=true;
      if(price<=o.price*1.045)o.price=Math.max(price,o.price);
      else o.reply='Alıcı karşı teklifi reddetti. İlk teklif geçerli.';
      break;
    }
    case 'sell': {
      const o=v?.offers.find(x=>x.id===a.offer);
      if(!o||v.repair)fail('Geçerli teklif ve tamamlanmış işlem gerekli.');
      const secured=s.loans.find(x=>x.vehicle===v.id);
      s.cash+=o.price;if(secured)pay(s,secured,true,true);
      const financing=s.ledger.filter(x=>x.vehicle===v.id).reduce((n,x)=>n+x.expense,0);
      const profit=o.price-v.price-v.inspection-v.repairs-v.listingFee;
      const complaint=(!v.ad.disclosed&& (v.quality<1||['hasar','şasi','km'].includes(listings[v.car-1].issue)))?s.day+2:null;
      s.sales.push({id:v.id,car:v.car,day:s.day,price:o.price,profit,inspection:v.inspection,financing,complaint});
      s.inventory=s.inventory.filter(x=>x!==v);s.rep=Math.min(100,s.rep+3);
      entry(s,'Araç satışı',o.price,0,0,v.id);break;
    }
    case 'expand': if(s.rep<46||s.capacity>=9)fail('Genişleme için 46 itibar gerekli.');debit(s,35000);s.capacity+=2;entry(s,'Galeri genişletme',-35000,35000);break;
    case 'hire': if(s.rep<43||s.staff)fail('Çalışan için 43 itibar gerekli.');debit(s,8000);s.staff=true;entry(s,'İşe alım',-8000,8000);break;
    default:fail('İşlem geçersiz.');
  }
  s.rev++;s.ops.push(a.key);s.ops=s.ops.slice(-100);
  return s;
}
function minimum(c,t){
  const discount=c.seller==='Bireysel'?.08:c.seller==='Filo'?.047:.025;
  return round(c.price*(1-discount)-(t.evidence?Math.min(c.cost*.27,c.price*.08):0));
}
function inspectionPrice(s,mode){return round((mode==='full'?5000:mode==='sürüş'?1600:950)*(s.staff?.8:1))}
function listingPrice(s,pkg){return round(packages[pkg]*(s.staff?.8:1))}
function repairPrice(v,plan){
  const [factor,days,quality]=repairPlans[plan];
  return [round(listings[v.car-1].cost*factor*(1-v.quality)),days,quality];
}
function contradiction(c,t){
  return Boolean(t?.reports.some(r=>r.finding) &&
    (c.id===2&&t.chat.some(x=>x.question==='service')||c.issue==='şasi'&&t.chat.some(x=>x.question==='damage')));
}
function totals(s){
  const car=s.sales.reduce((n,x)=>n+x.profit,0);
  const allocated=new Set(s.sales.filter(x=>x.inspection!==0).map(x=>'inspection-'+x.car));
  const expenses=s.ledger.reduce((n,x)=>n+(allocated.has(x.vehicle)?0:x.expense),0);
  const revenue=s.ledger.reduce((n,x)=>n+x.revenue,0);
  return {car,expenses,revenue,net:car-expenses+revenue};
}
const api={initial,step,listings,checks,bodyPanels,bodyCondition,questions,auctions,packages,repairPlans,quote,early,upcoming,market,dayLabel,held,inspectionPrice,listingPrice,repairPrice,contradiction,totals};
if(typeof module!=='undefined') module.exports=api;
else window.Game=api;
})();
