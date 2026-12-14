'use strict';
const G=Game, root=document.querySelector('#app'), modal=document.querySelector('#modal'), toast=document.querySelector('#toast');
const key='galeri-defteri-v1';
let state=load(), screen='market', sub='list', detail=null, bankTab='overview', sort='recommended', filters={}, toastTimer;
function load(){
  const value=localStorage.getItem(key);
  const save=value?JSON.parse(value):G.initial();
  if(!save.appearance){save.theme='dark';save.appearance=1}
  return save;
}
const money=n=>new Intl.NumberFormat('tr-TR',{maximumFractionDigits:0}).format(n)+' TL';
const number=n=>new Intl.NumberFormat('tr-TR').format(n);
const esc=x=>String(x??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const icon=Effects.icon;
const actionIcons={
  end:'calendar',filters:'funnel',inspect:'inspect',inspection:'inspect',offer:'offer',last:'offer',
  repair:'wrench',transfer:'wallet',loan:'bank',buy:'wallet',sell:'check',back:'turn',car:'arrow',stock:'garage'
};
const titles={market:'Piyasa',garage:'Galeri',messages:'Mesajlar',bank:'Banka',reports:'Raporlar'};
const kinds={standard:'İşletme kredisi',stock:'Stok kredisi',overdraft:'Ek hesap'};
const button=(label,action,classes='secondary')=>`<button type="button" class="${classes}" data-act="${action}">${icon(actionIcons[action.split(':')[0]])}${label}</button>`;
const field=(label,name,value='',type='number')=>`<label>${label}<input name="${name}" type="${type}" value="${esc(value)}" ${type==='number'?'min="1" step="1" inputmode="numeric"':''}></label>`;
const select=(label,name,options,current='')=>`<label>${label}<select name="${name}">${options.map(([v,t])=>`<option value="${esc(v)}" ${String(current)===String(v)?'selected':''}>${esc(t)}</option>`).join('')}</select></label>`;
const row=(name,value)=>`<div class="line"><span>${name}</span><strong>${value}</strong></div>`;
const block=(title,html)=>`<section class="panel"><h2>${title}</h2>${html}</section>`;
const empty=(title,body)=>block(title,`<p>${body}</p>`);
const carName=c=>esc(c.brand+' '+c.model);
const image=c=>`<div class="photo"><img src="photos/${c.photo||c.id}.jpg" alt="${carName(c)} temsili görseli" loading="lazy"></div>`;
const carInfo=c=>`${c.year} · ${number(c.km)} km · ${c.region}`;
function notify(msg){
  if(modal.open){const error=modal.querySelector('[role="alert"]');error.textContent=msg;error.hidden=false;return}
  toast.textContent=msg;toast.classList.add('visible');clearTimeout(toastTimer);toastTimer=setTimeout(()=>toast.classList.remove('visible'),3800)}
function act(payload,revision=state.rev){
  try{
    const current=load();
    const next=G.step(current,{...payload,rev:revision,key:globalThis.crypto?.randomUUID?.()||Date.now()+'-'+Math.random()});
    if(next===current){state=current;render();notify('Ekran güncellendi.');return false}
    localStorage.setItem(key,JSON.stringify(next));state=next;render();return true;
  }catch(e){notify(e.message);return false}
}
function showDialog(title,markup,options={}){
  const replacing=modal.open;
  modal.classList.toggle('inspection',Boolean(options.inspection));
  modal.innerHTML=`<form method="dialog"><div class="dialog-head"><h2 id="dialog-title">${title}</h2>
    <button type="button" class="icon dialog-close" aria-label="Kapat">${icon('close')}</button></div>
    ${markup}<p class="notice" role="alert" hidden></p>
    <button class="primary wide" type="submit">${icon(options.callback?'check':'close')}${options.label||'Kapat'}</button></form>`;
  modal.querySelector('.dialog-close').onclick=()=>Effects.exitDialog(modal);
  modal.querySelector('form').onsubmit=event=>{
    event.preventDefault();
    if(modal.classList.contains('closing'))return;
    if(!options.callback || options.callback(Object.fromEntries(new FormData(event.currentTarget)))){
      Effects.exitDialog(modal);
    }
  };
  if(!replacing)modal.showModal();
  else modal.querySelector('.dialog-close').focus({preventScroll:true});
  modal.scrollTop=0;
  Effects.enterDialog(modal,replacing);
}
modal.addEventListener('cancel',event=>{event.preventDefault();Effects.exitDialog(modal)});
function confirm(title,markup,callback,label='Onayla'){
  const rev=state.rev;
  showDialog(title,markup,{label,callback:data=>callback(data,rev)});
}
function transact(title,markup,payload,label){confirm(title,markup,(_,rev)=>act(payload,rev),label)}
function navigate(change,scroll=false){
  const previous=root.querySelector('.view');
  const box=previous?.getBoundingClientRect();
  const outgoing=previous?.cloneNode(true);
  change();
  render();
  if(scroll)window.scrollTo(0,0);
  if(!outgoing || !box?.height || matchMedia('(prefers-reduced-motion: reduce)').matches)return;
  document.querySelector('.view-outgoing')?.remove();
  outgoing.className='view-outgoing';
  outgoing.inert=true;
  outgoing.setAttribute('aria-hidden','true');
  Object.assign(outgoing.style,{left:box.left+'px',top:box.top+'px',width:box.width+'px'});
  document.body.append(outgoing);
  outgoing.addEventListener('animationend',event=>{if(event.target===outgoing)outgoing.remove()});
}
function go(next){navigate(()=>{screen=next;detail=null},true)}
function render(){
  document.documentElement.dataset.theme=state.theme;
  document.querySelector('meta[name="theme-color"]').content=state.theme==='dark'?'#181a20':'#f3f5f9';
  const next=G.upcoming(state).find(x=>x.amount>0);
  const offers=state.inventory.reduce((n,v)=>n+v.offers.length,0);
  root.innerHTML=`
  <header class="shell brandbar"><div class="brand"><span class="logo">GD</span><div>Galeri Defteri<small>İKİNCİ EL TİCARETİ</small></div></div>
    <div class="actions"><button class="icon" data-act="sound" aria-label="Dokunma sesi" aria-pressed="${!Effects.isMuted()}">${icon(Effects.isMuted()?'mute':'sound')}</button><button class="icon" data-act="theme" aria-label="Temayı değiştir">${icon(state.theme==='light'?'moon':'sun')}</button> ${button('Günü bitir','end','primary')}</div></header>
  <main class="shell">
    <section class="dashboard"><div class="dashhead"><span>GALERİ ÖZETİ</span><span>Gün ${state.day} · ${G.dayLabel(state.day)}</span></div>
    <div class="metrics"><div><small>Kasa</small><b>${money(state.cash)}</b></div><div><small>Gelecek ödeme</small><b>${next?money(next.amount):'—'}</b></div><div><small>Stok</small><b>${state.inventory.length}/${state.capacity}</b></div><div><small>Bekleyen teklifler</small><b>${offers}</b></div></div></section>
    ${state.notices[0]?.day===state.day?`<div class="notice">${esc(state.notices.filter(n=>n.day===state.day).map(n=>n.message).join(' · '))}</div>`:''}
    <div class="view">${detail?.kind==='car'?carDetail(detail.id):detail?.kind==='stock'?stockDetail(detail.id):({market,garage,messages,bank,reports})[screen]()}</div>
  </main>
  <nav class="bottom"><div class="shell">${Object.keys(titles).map(x=>`<button data-act="nav:${x}" ${screen===x?'aria-current="page"':''}>${icon(x)}${titles[x]}</button>`).join('')}</div></nav>`;
}
function market(){
  if(sub==='auction')return `${marketHeading()}<div class="cards">${G.auctions.map(a=>{
    const c=G.listings[a.car-1], b=state.bids[a.id], result=state.auctionHistory[a.id];
    return block(carName(c),`${image(c)}${row('Kapanış',G.dayLabel(a.due))}${row('Açılış teklifi',money(a.start))}
      <p>İnceleme raporu · ${G.checks[c.issue]} kusuru kaydedildi. Tahmini onarım ${money(c.cost)}.</p>
      ${row('Teklif geçmişi',(b?.history||result?.history)?.map(x=>'Gün '+x.day+' · '+money(x.max)).join('<br>')||'Henüz teklif yok')}
      ${result?row('Sonuç',result.won?'Kazanıldı · '+money(result.price):'Kapandı · '+money(result.closing)) : button('Maksimum teklif','bid:'+a.id,'primary')}`);
  }).join('')}</div>`;
  let pool=G.listings.filter(c=>!state.removed.includes(c.id)&&(!c.unlock||state.rep>=c.unlock));
  const contains=(v,q)=>String(v).toLocaleLowerCase('tr').includes(q.toLocaleLowerCase('tr'));
  pool=pool.filter(c=>(!filters.brand||contains(c.brand,filters.brand))&&(!filters.model||contains(c.model,filters.model))&&(!filters.year||c.year>=Number(filters.year))&&(!filters.km||c.km<=Number(filters.km))&&(!filters.price||c.price<=Number(filters.price))&&(!filters.region||c.region===filters.region)&&(!filters.damage||(filters.damage==='known')===c.known));
  const order={price:(a,b)=>a.price-b.price,high:(a,b)=>b.price-a.price,year:(a,b)=>b.year-a.year,km:(a,b)=>a.km-b.km,age:(a,b)=>a.age-b.age,brand:(a,b)=>a.brand.localeCompare(b.brand,'tr'),model:(a,b)=>a.model.localeCompare(b.model,'tr'),region:(a,b)=>a.region.localeCompare(b.region,'tr'),damage:(a,b)=>Number(a.known)-Number(b.known)};
  if(order[sort])pool.sort(order[sort]);
  return `${marketHeading()}<div class="toolbar"><span>${pool.length} ilan</span><div>${button('Filtreler'+(Object.values(filters).some(Boolean)?' •':''),'filters')}${select('','sort',[['recommended','Önerilen'],['price','En düşük fiyat'],['high','En yüksek fiyat'],['year','En yeni model yılı'],['km','En düşük kilometre'],['age','En yeni ilan'],['brand','Marka'],['model','Model'],['region','Bölge'],['damage','Hasar beyanı']],sort)}</div></div>
  <div class="cards">${pool.map(c=>`<article class="card">${image(c)}<div class="carbody"><div class="meta"><span>${c.segment}</span><span>${c.age+state.day-1} gündür yayında</span></div>
    <div class="cartitle"><h2>${carName(c)}</h2><b>${money(c.price)}</b></div><div class="subline">${carInfo(c)}</div>
    <p>${esc(c.description)}</p><div class="market-range"><span>Tahmini piyasa</span><b>${range(c)}</b></div>
    ${button('İlanı incele','car:'+c.id,'secondary wide cardbutton')}</div></article>`).join('')||empty('İlan bulunamadı','Filtreleri değiştirerek tekrar ara.')}</div>`;
}
function marketHeading(){return `<div class="heading"><div><h1>${sub==='list'?'İkinci El Piyasası':'İhaleler'}</h1><p>${sub==='list'?'İlanları karşılaştır, ekspertiz yap ve teklif ver.':'Raporları incele ve teklif üst sınırını belirle.'}</p></div><div class="tabs">${button('İlanlar','sub:list',sub==='list'?'selected':'')}${button('İhaleler','sub:auction',sub==='auction'?'selected':'')}</div></div>`}
function range(c){const n=G.market(c,state.day);return money(Math.round(n*.93/1000)*1000)+' – '+money(Math.round(n*1.04/1000)*1000)}
const bodyStatus={
  clear:{label:'Sorun yok',symbol:'check'},
  painted:{label:'Boyalı',symbol:'paint'},
  replaced:{label:'Değiştirilmiş',symbol:'replace'},
  unchecked:{label:'Kontrol edilmedi',symbol:'dash'}
};
function bodyMap(car,reports){
  const modes=G.bodyCondition(car,reports);
  return `<div class="body-report"><div class="body-map" aria-label="Üstten görünüm ve kaporta parçaları">
    ${Object.entries(G.bodyPanels).map(([part,name],i)=>{
      const state=modes[part]||'unchecked', {label,symbol}=bodyStatus[state];
      return `<button type="button" class="body-part ${state}" style="--part-order:${i}" data-part="${part}" data-condition="${state}" aria-label="${name}: ${label}" aria-pressed="false">${icon(symbol)}<span>${name}</span></button>`;
    }).join('')}
  </div><div class="body-legend">${Object.entries(bodyStatus).map(([state,{label,symbol}])=>
    `<span class="${state}">${icon(symbol)}${label}</span>`).join('')}</div>
    <p class="body-selection" aria-live="polite">Durumunu görmek için parçaya dokun.</p></div>`;
}
function reportFinding(car,report){
  if(report.mode==='boya'){
    const conditions=Object.values(G.bodyCondition(car,[report]));
    const painted=conditions.filter(condition=>condition==='painted').length;
    const replaced=conditions.filter(condition=>condition==='replaced').length;
    const labels=[painted&&painted+' boyalı parça',replaced&&replaced+' değişen parça'].filter(Boolean);
    if(labels.length)return labels.join(' · ');
  }
  return report.finding?'Bulgu · '+G.checks[report.finding]:'Belirti görülmedi';
}
function inspectionDialog(car,mode){
  const reports=state.threads[car.id]?.reports||[];
  const heading=mode?'Ekspertiz · '+(G.checks[mode]||'Kapsamlı'):'Ekspertiz raporu';
  const body=bodyMap(car,reports);
  const details=`<div class="inspection-result"><h3>${carName(car)}</h3>
    ${reports.map(report=>row(G.checks[report.mode],reportFinding(car,report))).join('')}
    ${reports.some(report=>report.mode==='boya')?'':'<p>Kaporta renkleri boya kontrolü yapıldığında görünür.</p>'}</div>`;
  if(!mode){showDialog(heading,`<div class="inspection-layout">${body}${details}</div>`,{inspection:true});return}
  const rev=state.rev;
  const charge=row('Kasadan ödenecek',money(G.inspectionPrice(state,mode)));
  showDialog(heading,`<div class="inspection-layout">${body}<div>${details}${charge}</div></div>`,
    {inspection:true,label:'Kontrolü başlat',callback:()=>{
      if(act({type:'inspect',car:car.id,check:mode},rev))inspectionDialog(car);
      return false;
    }});
}
modal.addEventListener('click',event=>{
  const part=event.target.closest('[data-part]');
  if(!part)return;
  modal.querySelectorAll('[data-part][aria-pressed="true"]').forEach(button=>button.setAttribute('aria-pressed','false'));
  part.setAttribute('aria-pressed','true');
  const selection=modal.querySelector('.body-selection');
  const {label,symbol}=bodyStatus[part.dataset.condition];
  selection.className='body-selection '+part.dataset.condition;
  selection.innerHTML=icon(symbol)+' '+G.bodyPanels[part.dataset.part]+' · '+label;
  selection.getAnimations().forEach(animation=>animation.cancel());
  selection.animate([{opacity:.25, transform:'translateY(3px)'},{opacity:1,transform:'none'}],
    {duration:matchMedia('(prefers-reduced-motion: reduce)').matches?1:170});
});
function carDetail(id){
  const c=G.listings[id-1], t=state.threads[id]||{chat:[],reports:[],offers:[],trust:100}, ended=state.removed.includes(id), evidence=G.contradiction(c,t);
  return `${button('Geri','back','text-btn')}<div class="heading"><div><h1>${carName(c)}</h1><p>${carInfo(c)} · ${c.seller}</p></div><b class="big">${money(c.price)}</b></div>
  <div class="detailgrid"><div>${block('İlan bilgileri',`${image(c)}<p>${esc(c.description)}</p>${row('Piyasa tahmini',range(c))}${row('İlan yaşı',(c.age+state.day-1)+' gün')}${row('Hasar beyanı',c.known?'Hasar veya boya beyanı var':'İlanda belirtilmemiş')}`)}
  ${block('Satıcıyla görüş',`${t.chat.map(x=>`<div class="chat"><b>${G.questions[x.question]}</b><p>${esc(x.answer)}</p></div>`).join('')}
  ${ended?'':Object.keys(G.questions).filter(q=>!t.chat.some(x=>x.question===q)).map(q=>button(G.questions[q],'ask:'+q)).join(' ')}`)}</div>
  <div>${block('Ekspertiz ve test sürüşü',`${t.reports.map(r=>row(G.checks[r.mode],reportFinding(c,r))+(r.note?`<p>${r.note}</p>`:'' )).join('')}
  ${t.reports.length?button('2D ekspertiz raporu','inspection','secondary wide'):''}
  ${evidence?`<p class="notice">Satıcının yanıtı ekspertiz bulgusuyla çelişiyor.</p>`:''}
  ${ended?'':`<div class="button-group">${Object.keys(G.checks).filter(q=>!t.reports.some(r=>r.mode===q)).map(q=>button(G.checks[q]+' · '+money(G.inspectionPrice(state,q)),'inspect:'+q)).join('')}
  ${button('Kapsamlı ekspertiz · '+money(G.inspectionPrice(state,'full')),'inspect:full','primary')}</div>`}`)}
  ${block('Pazarlık',`${row('Satıcı güveni',t.trust+'/100')}${t.offers.length?row('Gönderilen teklifler',t.offers.map(money).join(' · ')):''}
  ${t.reply?row(esc(t.reply),t.counter?money(t.counter):''):''}
  ${ended?'<p>Araç galeriye alındı.</p>':`<div class="button-group">${button('Teklif ver','offer')}${button('Son fiyatı sor','last')}${button('Vazgeç','back')}${t.reports.some(r=>r.finding)&&!t.evidence?button(evidence?'Çelişkiyi göster':'Rapor bulgusunu göster','evidence'):''}${button('Satın al · '+money(t.counter||c.price),'buy','primary')}</div>`}`)}</div></div>`;
}
function garage(){
  return `<div class="heading"><div><h1>Galerim</h1><p>${state.inventory.length} araç · ${state.capacity} park yeri · ${state.rep} itibar</p></div></div>
  <div class="cards">${state.inventory.map(v=>{
    const c=G.listings[v.car-1];return `<article class="card">${image(c)}<div class="carbody"><h2>${carName(c)}</h2><p>${v.repair?'Tamirde':v.ad?'Satışta':'Stokta'} · ${state.day-v.day} gün · ${money(v.price)}</p>${button('Araç dosyası','stock:'+v.id,'secondary wide')}</div></article>`;
  }).join('')||empty('Stok boş','Piyasa veya ihaleden aldığın araçlar burada görünür.')}</div>
  ${block('Galeri yönetimi',`${row('Segmentler',state.rep>=49?'Binek, SUV, ticari ve premium':'Premium araçlar 49 itibarda açılır')}${row('Çalışan',state.staff?'Ekspertiz ve ilan paketlerinde %20 tasarruf':'43 itibarda açılır')}${row('Kira',money(state.lean?4800:7500)+' / hafta')}
  <div class="button-group">${state.capacity<9?button('Kapasiteyi artır · 35.000 TL','expand'):''}${!state.staff?button('Çalışan işe al · 8.000 TL','hire'):''}${!state.lean?button('Masrafları kıs','lean'):''}</div>`)}`;
}
function stockDetail(id){
  const v=state.inventory.find(x=>x.id===id);
  if(!v)return garage();
  const c=G.listings[v.car-1];
  return `${button('Geri','back','text-btn')}<div class="heading"><div><h1>${carName(c)}</h1><p>${carInfo(c)}</p></div></div>
  <div class="detailgrid"><div>${block('Araç dosyası',`${image(c)}${row('Alış',money(v.price))}${row('Ekspertiz',money(v.inspection))}${row('Onarım',money(v.repairs))}${row('İlan gideri',money(v.listingFee))}${row('Stokta geçen süre',(state.day-v.day)+' gün')}${row('Kusur',v.known?G.checks[c.issue]:'Satın alımdan sonra teşhis edilebilir')}${row('Onarım kapsamı','%'+Math.round(v.quality*100))}`)}
  ${block('Onarım',v.repair?row('Bitmemiş işlem · '+v.repair.plan,G.dayLabel(v.repair.due)):v.quality>=1?'<p>Onarım tamamlandı. Varsa geçmiş hasar kaydı araç dosyasında kalır.</p>':
    `${!v.known?'<p>Servis ön tanısı · '+G.checks[c.issue]+'</p>':''}${Object.keys(G.repairPlans).filter(p=>G.repairPlans[p][2]>v.quality).map(p=>{const [cost,days,quality]=G.repairPrice(v,p);return row(p+' · '+days+' gün · %'+quality*100,button(money(cost),'repair:'+p))}).join('')}`)}
  </div><div>${block('Satış ilanı',`${v.repair?'<p class="notice">Onarım tamamlanana kadar satış onaylanamaz.</p>':''}${v.ad?row('İlan fiyatı',money(v.ad.ask))+row('Fotoğraf paketi',esc(v.ad.package))+row('Hasar açıklaması',v.ad.disclosed?'Beyan edildi':'Beyan eklenmedi')+`<p>${esc(v.ad.description)}</p>`:''}
  ${button(v.ad?'İlanı düzenle':'İlan hazırla','listcar','primary')}`)}
  ${block('Alıcı teklifleri',v.offers.map(o=>`<div class="quote">${row(esc(o.name),money(o.price))}${o.reply?`<p>${esc(o.reply)}</p>`:''}<div class="button-group">${o.countered?'':button('Karşı teklif','counter:'+o.id)}${button('Satışı onayla','sell:'+o.id,'primary')}</div></div>`).join('')||'<p>İlan yayına girdikten sonra oyun günlerini ilerlet.</p>')}</div></div>`;
}
function messages(){
  return `<div class="heading"><div><h1>Mesajlar</h1><p>Satıcı görüşmeleri ve alıcı teklifleri.</p></div></div>${block('Görüşmeler',Object.entries(state.threads).map(([id,t])=>row(carName(G.listings[id-1]),button(t.chat.length+' mesaj','car:'+id))).join('')||'<p>İlan detayından satıcıya soru sorabilirsin.</p>')}${block('Alıcılar',state.inventory.filter(v=>v.offers.length).map(v=>row(carName(G.listings[v.car-1]),button(v.offers.length+' teklif','stock:'+v.id))).join('')||'<p>Bekleyen alıcı teklifi yok.</p>')}`;
}
function bank(){
  const tabs=[['overview','Hesaplar'],['credit','Krediler'],['ledger','Hareketler']];
  return `<div class="heading"><div><h1>Banka</h1><p>Kredi notu ${state.score}/100 · ${state.paid} başarılı ödeme</p></div>
  <div class="tabs">${tabs.map(([k,n])=>button(n,'bank:'+k,bankTab===k?'selected':'')).join('')}</div></div>`
  + (bankTab==='ledger'?block('Hesap hareketleri',state.ledger.map(x=>row('Gün '+x.day+' · '+esc(x.label),money(x.amount))).join('')||'<p>Henüz işlem yok.</p>'):
  bankTab==='credit'?`${block('Kredi başvurusu',Object.entries(kinds).map(([k,n])=>row(n,button('Teklifi hesapla','loan:'+k))).join(''))}
  ${block('Açık krediler',state.loans.map(l=>`<div class="quote"><h3>${kinds[l.kind]}</h3>${row('Kalan anapara',money(l.principal))}
  ${l.vehicle?row('Teminat',carName(G.listings[state.inventory.find(v=>v.id===l.vehicle).car-1])):''}
  ${l.schedule.map(x=>row(G.dayLabel(x.due),money(x.principal)+' anapara · '+money(x.interest)+' faiz')).join('')}
  ${l.late?row('Gecikme bedeli',money(l.penalty)):l.schedule[0].due<=state.day?row('Durum','Ek süre · '+G.dayLabel(l.schedule[0].due+2)):''}
  <div class="button-group">${button('Taksiti öde','pay:'+l.id)}${button('Erken kapat','close:'+l.id)}
  ${button('Otomatik ödeme '+(l.auto?'açık':'kapalı'),'auto:'+l.id)}${l.late&&!l.restructured?button('Yapılandır','restructure:'+l.id):''}</div></div>`).join('')||'<p>Açık kredi bulunmuyor.</p>')}`:
  `<div class="detailgrid"><div>${block('Kasa ve vadesiz',row('Kasa',money(state.cash))+row('Vadesiz hesap',money(state.checking))+(G.held(state)?row('İhale için ayrılan',money(G.held(state))):'')+
  `<div class="button-group">${button('Vadesize yatır','transfer:in','primary')}${button('Kasaya çek','transfer:out')}</div>`)}
  ${block('Vadeli mevduat',`${row('Toplam anapara',money(state.deposits.reduce((n,d)=>n+d.amount,0)))}
  ${state.deposits.map(d=>`<div class="quote">${row(G.dayLabel(d.due),money(d.amount+d.interest))}${button('Erken çek','withdraw:'+d.id)}</div>`).join('')}${button('Mevduat aç','deposit','primary')}`)}</div><div>
  ${block('Ödeme takvimi',G.upcoming(state).map(x=>row(G.dayLabel(x.day)+' · '+esc(x.label),x.amount?money(x.amount):'')).join(''))}
  ${state.overhead?block('İşletme borcu',row('Açık tutar',money(state.overhead))+button('Borcu öde','overhead')):''}</div></div>`);
}
function reports(){
  const total=G.totals(state), week=Math.floor((state.day-1)/7)+1, suv=G.listings[5], change=Math.round((G.market(suv,state.day)/suv.value-1)*100);
  return `<div class="heading"><div><h1>Raporlar</h1><p>Satış sonuçları, işletme giderleri ve piyasa takvimi.</p></div></div>
  <div class="detailgrid"><div>${block('İşletme sonucu',row('Araç satış kârı',money(total.car))+row('İşletme ve finansman giderleri',money(total.expenses))+row('Diğer gelirler',money(total.revenue))+row('Toplam net sonuç',money(total.net)))}
  ${block('Araç başına sonuç',state.sales.map(x=>`<div class="quote"><h3>${carName(G.listings[x.car-1])}</h3>${row('Satış bedeli',money(x.price))}${row('Araç kârı',money(x.profit))}${row('Araca bağlı finansman gideri',money(x.financing))}${row('Finansman sonrası net',money(x.profit-x.financing))}</div>`).join('')||'<p>Tamamlanan satışlar burada görünür.</p>')}</div>
  <div>${block('Piyasa bülteni · '+week+'. hafta',`<p>SUV talebi başlangıca göre %${change} arttı. Kış yaklaştıkça SUV fiyatları haftalık yaklaşık %3 yükseliyor. Ticari araçlarda filo yenilemeleri üç haftalık fiyat döngüsü yaratıyor.</p>`)}
  ${block('Takvim',G.upcoming(state).map(x=>row(G.dayLabel(x.day)+' · '+esc(x.label),x.amount?money(x.amount):'')).join(''))}
  ${block('Bildirimler',state.notices.slice(0,12).map(n=>row(G.dayLabel(n.day),esc(n.message))).join('')||'<p>Yeni bildirim yok.</p>')}</div></div>`;
}
root.addEventListener('change',e=>{if(e.target.name==='sort')navigate(()=>{sort=e.target.value})});
root.addEventListener('click',e=>{
  const hit=e.target.closest('[data-act]');if(!hit)return;
  const [cmd,arg]=hit.dataset.act.split(':');
  const car=detail?.kind==='car'?G.listings[detail.id-1]:null;
  const v=detail?.kind==='stock'?state.inventory.find(x=>x.id===detail.id):null;
  const loan=state.loans.find(l=>l.id===arg);
  switch(cmd){
    case 'nav':go(arg);break;
    case 'theme':act({type:'theme'});break;
    case 'sound':{
      Effects.toggleSound();
      hit.setAttribute('aria-pressed',String(!Effects.isMuted()));
      hit.innerHTML=icon(Effects.isMuted()?'mute':'sound');
      break;
    }
    case 'back':navigate(()=>{detail=null});break;
    case 'sub':navigate(()=>{sub=arg});break;
    case 'bank':navigate(()=>{bankTab=arg});break;
    case 'car':case 'stock':navigate(()=>{detail={kind:cmd,id:cmd==='car'?Number(arg):arg}},true);break;
    case 'end':transact('Günü bitir',`<p>Gün ${state.day+1} · ${G.dayLabel(state.day+1)}</p>`+G.upcoming(state).filter(x=>x.day===state.day+1).map(x=>row(esc(x.label),x.amount?money(x.amount):'')).join(''),{type:'day'},'Sonraki gün');break;
    case 'filters':confirm('İlan filtreleri',field('Marka','brand',filters.brand,'text')+field('Model','model',filters.model,'text')+
      field('En düşük model yılı','year',filters.year)+field('En yüksek kilometre','km',filters.km)+field('En yüksek fiyat (TL)','price',filters.price)+
      select('Bölge','region',[['','Tümü'],...['İstanbul','İzmir','Ankara','Bursa'].map(x=>[x,x])],filters.region)+
      select('Hasar durumu','damage',[['','Tümü'],['known','Beyan var'],['unknown','Beyan yok']],filters.damage),data=>{filters=data;render();return true},'Filtreleri uygula');break;
    case 'ask':act({type:'ask',car:car.id,question:arg});break;
    case 'inspect':inspectionDialog(car,arg);break;
    case 'inspection':inspectionDialog(car);break;
    case 'evidence':act({type:'evidence',car:car.id});break;
    case 'last':act({type:'negotiate',car:car.id,last:true});break;
    case 'offer':confirm('Satıcıya teklif',field('Teklif tutarı (TL)','amount',car.price),(d,rev)=>act({type:'negotiate',car:car.id,amount:Number(d.amount)},rev),'Teklifi gönder');break;
    case 'buy':transact('Satın al · '+carName(car),row('Kasadan ödenecek',money(state.threads[car.id]?.counter||car.price)),{type:'buy',car:car.id});break;
    case 'bid':{
      const a=G.auctions.find(x=>x.id===arg);
      confirm('Maksimum teklif',`<p>Kapanışa kadar üst sınır kasada ayrılır. Kazanırsan kapanış bedeli bir kez tahsil edilir.</p>`+
        field('Üst sınır (TL)','amount',state.bids[arg]?.max||a.start),(d,rev)=>act({type:'bid',id:arg,amount:Number(d.amount)},rev));break;
    }
    case 'repair':{
      const [amount,days,quality]=G.repairPrice(v,arg);
      transact(arg+' onarım',row('Kasadan ödenecek',money(amount))+row('Teslim',G.dayLabel(state.day+days))+row('Kusur ve kapsam',G.checks[G.listings[v.car-1].issue]+' · %'+quality*100),{type:'repair',id:v.id,plan:arg});break;
    }
    case 'listcar':confirm('Satış ilanı',field('İlan fiyatı (TL)','amount',v.ad?.ask||G.market(G.listings[v.car-1],state.day))+
      select('Fotoğraf paketi','package',Object.keys(G.packages).map(p=>[p,p+' · '+money(G.listingPrice(state,p))]),v.ad?.package)+
      `<label>Açıklama<textarea name="description" maxlength="500">${esc(v.ad?.description)}</textarea></label><label class="check"><input name="disclosed" type="checkbox" ${v.ad?.disclosed?'checked':''}> Mevcut kusuru ve geçmiş hasarı ilanda belirt</label>`,
      (d,rev)=>act({type:'list',id:v.id,amount:Number(d.amount),package:d.package,description:d.description,disclosed:d.disclosed==='on'},rev),'Yayınla');break;
    case 'counter':confirm('Alıcıya karşı teklif',field('Karşı teklif (TL)','amount',v.offers.find(o=>o.id===arg).price),(d,rev)=>act({type:'counterBuyer',id:v.id,offer:arg,amount:Number(d.amount)},rev),'Teklifi gönder');break;
    case 'sell':{
      const o=v.offers.find(x=>x.id===arg), l=state.loans.find(x=>x.vehicle===v.id), debt=l?G.early(l,state.day).amount:0;
      transact('Satış onayı',row('Satış bedeli',money(o.price))+row('Kapanacak teminat borcu',money(debt))+row('Satıştan kalan nakit',money(o.price-debt)),{type:'sell',id:v.id,offer:arg});break;
    }
    case 'expand':transact('Galeri genişletme',row('Maliyet',money(35000))+row('Kapasite','+2 araç'),{type:'expand'});break;
    case 'hire':transact('Çalışan işe al',row('İşe alım gideri',money(8000))+row('Haftalık maaş',money(4500)),{type:'hire'});break;
    case 'lean':transact('Masrafları kıs',row('Yeni haftalık kira',money(4800)),{type:'lean'});break;
    case 'overhead':transact('İşletme borcu',row('Ödeme',money(state.overhead)),{type:'overhead'});break;
    case 'transfer':confirm(arg==='in'?'Vadesize para yatır':'Kasaya para çek',field('Transfer tutarı (TL)','amount'),(d,rev)=>act({type:'transfer',direction:arg,amount:Number(d.amount)},rev),'Transferi onayla');break;
    case 'deposit':confirm('Vadeli mevduat',field('Vadesiz hesaptan ayrılacak tutar (TL)','amount',state.checking)+select('Vade','days',[[7,'7 gün'],[14,'14 gün'],[28,'28 gün']]),(d,rev)=>{
      const amount=Number(d.amount), days=Number(d.days), interest=Math.round(amount*days*.00065);
      confirm('Mevduat onayı',row('Anapara',money(amount))+row('Vade',G.dayLabel(state.day+days))+row('Vade sonu toplam',money(amount+interest))+row('Erken çekimde kaybedilecek faiz',money(interest)),()=>act({type:'deposit',amount,days},rev));return false;
    },'Getiriyi hesapla');break;
    case 'withdraw':{
      const d=state.deposits.find(x=>x.id===arg);
      transact('Mevduatı erken çek',row('Vadesize dönecek tutar',money(d.amount))+row('Kaybedilecek faiz',money(d.interest)),{type:'withdraw',id:arg});break;
    }
    case 'loan':confirm(kinds[arg],field('Talep edilen tutar (TL)','amount',arg==='overdraft'?30000:100000)+
      (arg==='overdraft'?'<p>Vade · 3 oyun günü</p>':select('Haftalık taksit','term',[[2,'2 taksit'],[4,'4 taksit'],[6,'6 taksit']],4))+
      (arg==='stock'?select('Teminat aracı','vehicle',[['','Araç seç'],...state.inventory.map(v=>[v.id,carName(G.listings[v.car-1])])]):''),(d,rev)=>{
      const amount=Number(d.amount), term=Number(d.term||2), q=G.quote(state,arg,amount,term,d.vehicle), currency=q.schedule[0];
      confirm('Kredi teklifi',row('Limit',money(q.limit))+row('Dönem faizi','%'+(q.rate*100).toLocaleString('tr-TR',{maximumFractionDigits:2}))+row('Başvuru masrafı',money(q.fee))+
        row('Kasaya geçecek net tutar',money(amount-q.fee))+row('İlk ödeme tarihi',G.dayLabel(currency.due))+
        q.schedule.map((x,i)=>row((i+1)+'. taksit · '+G.dayLabel(x.due),money(x.principal+x.interest))).join('')+
        row('Toplam geri ödeme ve masraf',money(q.total))+(q.rejection?`<p class="notice">${esc(q.rejection)}</p>`:''),
        ()=>q.rejection?true:act({type:'borrow',amount,term,kind:arg,vehicle:d.vehicle},rev),q.rejection?'Kapat':'Krediyi kullan');return false;
    },'Teklifi göster');break;
    case 'auto':act({type:'auto',id:arg});break;
    case 'pay':case 'close':{
      const q=G.early(loan,state.day), x=loan.schedule[0], early=cmd==='close';
      transact(early?'Erken kredi kapama':'Taksit ödemesi',row('Ödenecek tutar',money(early?q.amount:x.principal+x.interest+(loan.penalty||0)))+
        (early?row('Faiz tasarrufu',money(q.saving)):row('Anapara / faiz',money(x.principal)+' / '+money(x.interest))),{type:'pay',id:arg,all:early});break;
    }
    case 'restructure':transact('Borç yapılandırma',row('İlk yeni vade',G.dayLabel(state.day+7))+
      row('Ek toplam faiz',money(Math.round(loan.principal*.006)*loan.schedule.length)),{type:'restructure',id:arg});break;
  }
});
render();
