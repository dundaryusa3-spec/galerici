'use strict';
const G=Game, root=document.querySelector('#app'), modal=document.querySelector('#modal'), toast=document.querySelector('#toast');
const key='galeri-defteri-v1';
let state=load(), screen='market', sub='list', detail=null, bankTab='overview', sort='recommended', filters={}, compared=[], toastTimer;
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
  repair:'wrench',compare:'reports',visit:'market',deliver:'check',stockAuction:'garage',revise:'offer',transfer:'wallet',loan:'bank',buy:'wallet',sell:'check',back:'turn',car:'arrow',stock:'garage'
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
const image=(c,overlay='')=>`<div class="photo"><img src="photos/${c.photo||c.id}.jpg" alt="${carName(c)} temsili görseli" loading="lazy">${overlay}</div>`;
const carInfo=c=>`${c.year} · ${number(c.km)} km · ${c.gear||'Otomatik'} · ${c.region}`;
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
  Effects.cancelExit(modal);
  modal.classList.toggle('inspection',Boolean(options.inspection));
  modal.classList.toggle('workspace-dialog',Boolean(options.wide));
  modal.innerHTML=`<form method="dialog"><div class="dialog-head"><h2 id="dialog-title">${title}</h2>
    <button type="button" class="icon dialog-close" aria-label="Kapat">${icon('close')}</button></div>
    <div class="dialog-body">${markup}<p class="notice" role="alert" hidden></p></div>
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
  const metric=(label,value,symbol,tone)=>`<div class="status-tile ${tone}">${icon(symbol)}<div><small>${label}</small><b>${value}</b></div></div>`;
  root.innerHTML=`
  <header class="cockpit"><div class="shell brandbar">
    <div class="brand"><span class="logo">GD</span><div>Galeri Defteri</div></div>
    <div class="status-metrics" aria-label="Galeri özeti">
      ${metric('Kasa',money(state.cash),'wallet','positive')}
      ${metric('Gelecek ödeme',next?money(next.amount):'—','calendar','warm')}
      ${metric('Stok',state.inventory.length+'/'+state.capacity,'garage','positive')}
      ${metric('Teklif',offers,'messages','cool')}
    </div>
    <div class="actions"><div class="game-date"><small>Gün ${state.day}</small><b>${G.dayLabel(state.day)}</b></div>
      <button class="icon incident-bell" data-act="incidents" aria-label="Galeri olayları">
        ${icon('alert')}${G.activeIncidents(state).length?`<b>${G.activeIncidents(state).length}</b>`:''}
      </button>
      <button class="icon" data-act="sound" aria-label="Dokunma sesi" aria-pressed="${!Effects.isMuted()}">${icon(Effects.isMuted()?'mute':'sound')}</button>
      <button class="icon" data-act="theme" aria-label="Temayı değiştir">${icon(state.theme==='light'?'moon':'sun')}</button>
      ${button('Günü bitir','end','primary')}
    </div></div></header>
  <main class="shell">
    ${incidentStrip()}
    ${state.notices[0]?.day===state.day?`<div class="notice">${esc(state.notices.filter(n=>n.day===state.day).map(n=>n.message).join(' · '))}</div>`:''}
    <div class="view">${detail?.kind==='car'?carDetail(detail.id):detail?.kind==='stock'?stockDetail(detail.id):({market,garage,messages,bank,reports})[screen]()}</div>
  </main>
  <nav class="bottom"><div class="shell">${Object.keys(titles).map(x=>`<button data-act="nav:${x}" ${screen===x?'aria-current="page"':''}>${icon(x)}${titles[x]}</button>`).join('')}</div></nav>`;
}
function incidentEffects(effect){
  const change=(amount,unit)=>((amount>0?'+':'−')+Math.abs(amount)+' '+unit);
  return [
    effect.cost?'İşletme gideri: '+money(effect.cost):'',
    effect.rep?change(effect.rep,'itibar'):'',
    effect.repair?'Açık tamirlerde +'+effect.repair+' gün':'',
    effect.offer?effect.days+' gün alıcı tekliflerinde '+change(effect.offer,'%'):''
  ].filter(Boolean);
}
function incidentStrip(){
  const pending=G.activeIncidents(state);
  if(!pending.length)return '';
  const incident=pending[0], event=G.incidentDefinition(incident);
  const subtitle=incident.status==='delegated'?'Çalışan ilgileniyor · '+G.dayLabel(incident.due):
    'Karar süresi · '+G.dayLabel(incident.deadline);
  return `<section class="incident-strip">${icon(event.icon)}<div><strong>${event.title}</strong><small>${subtitle}</small></div>
    ${button(pending.length>1?pending.length+' olayı gör':'Olayı aç',pending.length>1?'incidents':'incident:'+incident.id)}</section>`;
}
function incidentsDialog(){
  const pending=G.activeIncidents(state);
  const history=(state.incidents||[]).filter(i=>i.status==='closed').slice(0,8);
  const modifier=G.incidentSummary(state);
  showDialog('Galeri olayları',`
    ${modifier?row('Bugünkü alıcı tekliflerine etki',(modifier>0?'+':'')+modifier+'%'):''}
    <div class="incident-inbox">${pending.map(i=>{
      const event=G.incidentDefinition(i);
      return `<button type="button" data-open-incident="${i.id}" class="secondary incident-inbox-item">${icon(event.icon)}
        <span><strong>${event.title}</strong><small>${i.status==='delegated'?'Çalışanda':'Karar bekliyor'} · ${G.dayLabel(i.due||i.deadline)}</small></span>
        ${icon('arrow')}</button>`;
    }).join('')||'<p>Açık olay yok. Yeni durumlar oyun günleri ilerledikçe ortaya çıkar.</p>'}</div>
    ${history.length?`<details class="incident-history"><summary>Geçmiş olaylar</summary>${history.map(i=>row(
      G.dayLabel(i.closedAt)+' · '+G.incidentDefinition(i).title,
      i.outcome==='wait'?'Bekleme sonucu':i.outcome==='delegate'?'Çalışan tamamladı':'Müdahale edildi')).join('')}</details>`:''}`,
    {wide:true});
  modal.querySelectorAll('[data-open-incident]').forEach(button=>button.onclick=()=>openIncident(button.dataset.openIncident));
}
function openIncident(id){
  const incident=(state.incidents||[]).find(i=>i.id===id);
  if(!incident)return;
  const event=G.incidentDefinition(incident), rev=state.rev;
  if(incident.status==='closed'){
    const option=event.options[incident.outcome];
    const effects=incidentEffects(option.effect);
    showDialog(event.title,`<div class="incident-result">${icon('check')}<div><h3>${incident.outcome==='wait'?'Bekleme süresi doldu':'Olay kapandı'}</h3>
      <p>${option.title}</p></div></div>${effects.map(effect=>row(effect,'İşlendi')).join('')}`,{wide:true});
    return;
  }
  const choices=[['self','Kendin ilgilen','wrench'],['delegate','Çalışana devret','garage'],['wait','Bekle','calendar']];
  const heading=`<div class="incident-scene">${icon(event.icon)}<div><p>${event.description}</p><small>Karar penceresi ${G.dayLabel(incident.deadline)} başladığında kapanır.</small></div></div>`;
  const delegated=incident.status==='delegated';
  const content=delegated?`<div class="incident-result">${icon('garage')}<div><h3>Çalışan ilgileniyor</h3><p>Teslim · ${G.dayLabel(incident.due)}</p></div></div>`:
    `<div class="incident-options">${choices.map(([choice,label,symbol])=>{
      const option=G.incidentOption(state,incident,choice);
      const effects=incidentEffects(option.effect);
      return `<button type="button" class="incident-option ${choice}" data-incident-choice="${choice}" ${option.blocked?'disabled':''}>
        <span class="incident-choice-title">${icon(symbol)}${label}</span>
        <strong>${option.title}</strong><small>${option.cost?'Şimdi '+money(option.cost):'Şimdi ödeme yok'} · ${choice==='self'?'Bugün':G.dayLabel(option.due)}</small>
        <span class="incident-impact">${effects.length?effects.map(esc).join(' · '):'Ek sonuç yok'}</span>
        ${option.blocked?`<small class="incident-blocked">${esc(option.blocked)}</small>`:''}</button>`;
    }).join('')}</div>`;
  showDialog(event.title,heading+content,{wide:true,label:'Kapat'});
  modal.querySelectorAll('[data-incident-choice]').forEach(button=>button.onclick=()=>{
    const choice=button.dataset.incidentChoice;
    if(act({type:'incident',id,choice},rev))openIncident(id);
  });
}
function endDay(){
  const rev=state.rev;
  const tomorrow=state.day+1;
  showDialog('Günü bitir',`<p>Gün ${tomorrow} · ${G.dayLabel(tomorrow)}</p>`+
    G.upcoming(state).filter(x=>x.day===tomorrow).map(x=>row(esc(x.label),x.amount?money(x.amount):'')).join(''),
    {label:'Sonraki gün',callback:()=>{
      if(!act({type:'day'},rev))return false;
      const event=G.activeIncidents(state).find(i=>i.day===state.day);
      if(event){openIncident(event.id);return false}
      return true;
    }});
}
function market(){
  if(sub==='orders')return marketHeading()+ordersPanel();
  if(sub==='tips')return marketHeading()+tipsPanel();
  if(sub==='compare')return marketHeading()+comparisonPanel();
  if(sub==='auction')return `${marketHeading()}<div class="cards">${G.auctions.map(a=>{
    const c=G.listings[a.car-1], b=state.bids[a.id], result=state.auctionHistory[a.id];
    return block(carName(c),`${image(c)}${row('Kapanış',G.dayLabel(a.due))}${row('Açılış teklifi',money(a.start))}
      <p>İnceleme raporu · ${G.checks[c.issue]} kusuru kaydedildi. Tahmini onarım ${money(c.cost)}.</p>
      ${row('Teklif geçmişi',(b?.history||result?.history)?.map(x=>'Gün '+x.day+' · '+money(x.max)).join('<br>')||'Henüz teklif yok')}
      ${result?row('Sonuç',result.won?'Kazanıldı · '+money(result.price):'Kapandı · '+money(result.closing)) : button('Maksimum teklif','bid:'+a.id,'primary')}`);
  }).join('')}</div>`;
  let pool=G.listings.filter(c=>G.visibleListing(state,c));
  const contains=(v,q)=>String(v).toLocaleLowerCase('tr').includes(q.toLocaleLowerCase('tr'));
  pool=pool.filter(c=>(!filters.brand||contains(c.brand,filters.brand))&&(!filters.model||contains(c.model,filters.model))&&(!filters.segment||c.segment===filters.segment)&&(!filters.year||c.year>=Number(filters.year))&&(!filters.km||c.km<=Number(filters.km))&&(!filters.price||c.price<=Number(filters.price))&&(!filters.region||c.region===filters.region)&&(!filters.gear||c.gear===filters.gear)&&(!filters.damage||(filters.damage==='known')===c.known));
  const order={price:(a,b)=>a.price-b.price,high:(a,b)=>b.price-a.price,year:(a,b)=>b.year-a.year,km:(a,b)=>a.km-b.km,age:(a,b)=>a.age-b.age,brand:(a,b)=>a.brand.localeCompare(b.brand,'tr'),model:(a,b)=>a.model.localeCompare(b.model,'tr'),region:(a,b)=>a.region.localeCompare(b.region,'tr'),damage:(a,b)=>Number(a.known)-Number(b.known)};
  if(order[sort])pool.sort(order[sort]);
  return `${marketHeading()}<div class="toolbar"><span>${pool.length} ilan</span><div>${button('Filtreler'+(Object.values(filters).some(Boolean)?' •':''),'filters')}${Object.values(filters).some(Boolean)?button('Temizle','clearFilters'):''}${select('','sort',[['recommended','Önerilen'],['price','En düşük fiyat'],['high','En yüksek fiyat'],['year','En yeni model yılı'],['km','En düşük kilometre'],['age','En yeni ilan'],['brand','Marka'],['model','Model'],['region','Bölge'],['damage','Hasar beyanı']],sort)}</div></div>
  <div class="cards">${pool.map(c=>`<article class="card">${image(c,`<span class="photo-tag">${c.segment}</span><strong class="photo-price">${money(c.price)}</strong>`)}<div class="carbody"><div class="cartitle"><h2>${carName(c)}</h2></div><div class="meta"><span>${c.seller}</span><span>${c.age+state.day-1} gündür yayında</span></div><div class="subline">${carInfo(c)}</div>
    <p>${esc(c.description)}</p><div class="market-range"><span>Tahmini piyasa</span><b>${range(c)}</b></div>
    ${button('İlanı incele','car:'+c.id,'secondary wide cardbutton')}${compareButton(c)}</div></article>`).join('')||empty('İlan bulunamadı','Filtreleri değiştirerek tekrar ara.')}</div>`;
}
function marketHeading(){
  const sections={list:'İkinci El İlanları',auction:'İhaleler',orders:'Müşteri Siparişleri',tips:'Araç İhbarları',compare:'Karşılaştırma Masası'};
  const tabs=[['list','İlanlar'],['auction','İhaleler'],['orders','Siparişler'],['tips','İhbarlar'],['compare','Karşılaştır'+(compared.length?' · '+compared.length:'')]];
  return `<div class="heading terminal-heading"><div><small class="eyebrow">PİYASA</small><h1>${sections[sub]}</h1></div>
    <div class="tabs market-tabs">${tabs.map(([id,label])=>button(label,'sub:'+id,sub===id?'selected':'')).join('')}</div></div>`;
}
function compareButton(c){
  const selected=compared.includes(c.id);
  return `<button type="button" class="secondary compare-chip" data-act="compare:${c.id}" aria-pressed="${selected}">${icon(selected?'check':'reports')}${selected?'Seçildi':'Karşılaştır'}</button>`;
}
function ordersPanel(){
  const orders=G.activeOrders(state);
  return `<div class="cards opportunity-cards">${orders.map(order=>{
    const candidates=state.inventory.filter(v=>G.matchesOrder(v,order));
    return block(order.name,`<div class="opportunity-tag">${icon('calendar')}${order.completed?'Teslim edildi':'Son gün · '+G.dayLabel(order.due)}</div>
      <h3>${order.model||order.segment} · ${order.gear}</h3>
      ${row('Model yılı',order.minYear+' ve üzeri')}${row('Kilometre sınırı',number(order.maxKm)+' km')}
      ${row('Satış bütçesi',money(order.budget))}
      ${order.completed?row('Teslim edilen',carName(G.listings[order.completed.car-1])):
        candidates.length?candidates.map(v=>row(carName(G.listings[v.car-1]),v.quality>=1&&!v.repair&&!v.auction?button('Teslim et','deliver:'+v.id+':'+order.id,'primary'):button('Araç dosyası','stock:'+v.id))).join(''):
        `<p>Henüz uygun stok aracı yok.</p>${button('Uygun ilanları bul','orderSearch:'+order.id)}`}`);
  }).join('')||empty('Açık sipariş yok','Yeni talepler oyun günleri ilerledikçe gelir.')}</div>`;
}
function tipsPanel(){
  const available=G.tips.filter(t=>t.start<=state.day);
  return `<div class="cards opportunity-cards">${available.map(t=>{
    const result=state.tipResults?.[t.id], car=G.listings[t.car-1];
    const open=state.day<=t.due;
    let footer=button('Ziyaret et · '+money(t.fee),'visit:'+t.id,'primary');
    if(state.removed.includes(t.car))footer='<p>Araç galeriye alındı.</p>';
    else if(result?.found&&open)footer=button('Aracı incele','car:'+t.car,'primary');
    else if(result&&!result.found)footer='<p>Vardığında araç satılmıştı.</p>';
    else if(!open)footer='<p>İhbarın süresi doldu.</p>';
    return block(esc(t.contact),`<div class="opportunity-tag">${icon('calendar')}${G.dayLabel(t.due)} son gün</div><p>${esc(t.hint)}</p>
      ${row('Bölge',car.region)}${row('Ziyaret gideri',money(t.fee))}${footer}`);
  }).join('')}</div>`;
}
function comparisonPanel(){
  const cars=compared.map(id=>G.listings[id-1]).filter(c=>G.visibleListing(state,c));
  return `<div class="cards opportunity-cards">${cars.map(c=>{
    const q=G.comparisonQuote(state,c);
    const repair=q.confirmed?money(q.repair[0]):money(q.repair[0])+' – '+money(q.repair[1]);
    return block(carName(c),`${image(c)}<p>${carInfo(c)}</p>${row('Alış tutarı',money(q.price))}
      ${row(q.confirmed?'Bilinen onarım tahmini':'Onarım belirsizliği',repair)}
      ${row('4 taksitli finansman tahmini',q.rejection?'Limit yetersiz':money(q.finance))}
      ${q.rejection?'':row('Olası net araç sonucu',money(q.low)+' – '+money(q.high))}
      <p>${q.confirmed?'Hesap bilinen kusuru kullanır.':'Ekspertiz tamamlanmadan onarım aralığı tahminidir.'}</p>
      <div class="button-group">${button('İncele','car:'+c.id)}${button('Listeden çıkar','compare:'+c.id)}</div>`);
  }).join('')||empty('Karşılaştırılacak ilan seç','İlan kartlarından en fazla üç araç ekleyebilirsin.')}</div>`;
}
function range(c){const n=G.market(c,state.day);return money(Math.round(n*.93/1000)*1000)+' – '+money(Math.round(n*1.04/1000)*1000)}
const bodyStatus={
  clear:{label:'Sorun yok',symbol:'check'},
  painted:{label:'Boyalı',symbol:'paint'},
  replaced:{label:'Değiştirilmiş',symbol:'replace'},
  unchecked:{label:'Kontrol edilmedi',symbol:'dash'}
};
function bodyMap(car,reports,scan=false){
  const modes=G.bodyCondition(car,reports);
  return `<div class="body-report"><div class="body-map ${scan?'scan-active':''}" aria-label="Üstten görünüm ve kaporta parçaları">
    <span class="nose-marker" aria-hidden="true">ÖN ${icon('arrow')}</span><i class="glass windscreen" aria-hidden="true"></i><i class="glass rear-glass" aria-hidden="true"></i>${scan?'<i class="scan-line" aria-hidden="true"></i>':''}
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
function inspectionDialog(car,mode,scan=false){
  const reports=state.threads[car.id]?.reports||[];
  const heading=mode?'Ekspertiz · '+(G.checks[mode]||'Kapsamlı'):'Ekspertiz raporu';
  const body=bodyMap(car,reports,scan);
  const sections=[
    ['Kaporta',reports.filter(report=>report.mode==='boya'),'inspect'],
    ['Mekanik',reports.filter(report=>['motor','şanzıman','sürüş'].includes(report.mode)),'wrench'],
    ['Araç kayıtları',reports.filter(report=>['km','şasi','hasar'].includes(report.mode)),'reports']
  ];
  const identity=`<div class="report-identity"><h3>${car.year} · ${carName(car)}</h3><span>${carInfo(car)}</span></div>`;
  const details=`<div class="report-groups">${sections.map(([title,items,symbol])=>`<section><h3>${icon(symbol)}${title}</h3>
    ${items.length?items.map(report=>row(G.checks[report.mode],reportFinding(car,report))).join(''):'<p>Kontrol edilmedi</p>'}</section>`).join('')}</div>
    ${reports.some(report=>report.finding)?`<div class="report-estimate">${icon('wrench')}<div><small>Tespit edilen kusur için tahmini onarım</small><b>${money(car.cost)}</b></div></div>`:''}`;
  if(!mode){showDialog(heading,`<div class="inspection-layout">${identity}${body}${details}</div>`,{inspection:true,label:'Raporu kapat'});return}
  const rev=state.rev;
  const charge=row('Kasadan ödenecek',money(G.inspectionPrice(state,mode)));
  showDialog(heading,`<div class="inspection-layout">${identity}${body}${charge}</div>`,
    {inspection:true,label:'Kontrolü başlat',callback:()=>{
      if(act({type:'inspect',car:car.id,check:mode},rev))inspectionDialog(car,null,true);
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
  ${ended?'':`<div class="trade-bar"><div><small>Satıcı</small><strong>${c.seller}</strong></div><div class="button-group">
    ${button(t.reports.length?'Raporu aç':'Ekspertiz başlat',t.reports.length?'inspection':'inspect:full')}
    ${compareButton(c)}${button('Teklif ver','offer','primary')}</div></div>`}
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
function stockValue(v){
  const c=G.listings[v.car-1];
  const deduction=v.known?c.cost*(1-v.quality)+(['şasi','hasar','km'].includes(c.issue)?c.value*.06:0):0;
  return Math.max(1000,Math.round((G.market(c,state.day)-deduction)*(1-G.stockPressure(state,v).discount)/1000)*1000);
}
function stockCost(v){return v.price+v.inspection+v.repairs+v.listingFee}
function garage(){
  const stock=state.inventory;
  const capacity=state.capacity-stock.length;
  return `<div class="heading terminal-heading"><div><small class="eyebrow">STOK VE İŞLETME</small><h1>Galerim</h1></div>
    <p>${state.rep} itibar · ${capacity} boş park yeri</p></div>
  <div class="instrument-strip">
    <div>${icon('wallet')}<span>Stoka bağlanan<strong>${money(stock.reduce((n,v)=>n+stockCost(v),0))}</strong></span></div>
    <div>${icon('reports')}<span>Tahmini stok değeri<strong>${money(stock.reduce((n,v)=>n+stockValue(v),0))}</strong></span></div>
    <div>${icon('garage')}<span>Satışta<strong>${stock.filter(v=>v.ad).length} / ${stock.length}</strong></span></div>
  </div>
  <div class="cards garage-cards">${stock.map(v=>{
    const c=G.listings[v.car-1], status=v.auction?'İhalede':v.repair?'Tamirde':v.ad?'Satışta':'Stokta';
    return `<article class="card">${image(c,`<span class="photo-tag">${status}</span>`)}<div class="carbody"><h2>${carName(c)}</h2><p>${state.day-v.day} gündür stokta · ${money(v.price)}</p>${button('Araç dosyası','stock:'+v.id,'secondary wide')}</div></article>`;
  }).join('')}${capacity?`<section class="panel empty-bay">${icon('garage')}<h2>${capacity} boş park yeri</h2>${button('İlanlara git','nav:market')}</section>`:''}</div>
  <div class="detailgrid management-grid">
    ${block('Galeri yönetimi',`${row('Segmentler',state.rep>=49?'Binek, SUV, ticari ve premium':'Premium araçlar 49 itibarda açılır')}${row('Haftalık kira',money(state.lean?4800:7500))}
    <div class="button-group">${state.capacity<9?button('Kapasiteyi artır · 35.000 TL','expand'):''}${!state.lean?button('Masrafları kıs','lean'):''}</div>`)}
    ${block('Ekip',`<div class="role-card"><span class="role-mark">${icon('inspect')}</span><div><h3>Galeri asistanı</h3><p>Ekspertiz ve ilan paketlerinde %20 tasarruf.</p></div></div>
    ${row('Haftalık maaş',money(4500))}
    ${state.staff?row('Kadro','Aktif'):state.rep<43?row('Kadro','43 itibarda açılır'):button('Çalışan işe al · 8.000 TL','hire','primary')}`)}
  </div>`;
}
function stockDetail(id){
  const v=state.inventory.find(x=>x.id===id);
  if(!v)return garage();
  const c=G.listings[v.car-1];
  const pressure=G.stockPressure(state,v);
  const orders=G.activeOrders(state).filter(o=>!o.completed&&G.matchesOrder(v,o));
  return `${button('Geri','back','text-btn')}<div class="heading"><div><h1>${carName(c)}</h1><p>${carInfo(c)}</p></div></div>
  <div class="instrument-strip"><div>${icon('wallet')}<span>Araç maliyeti<strong>${money(stockCost(v))}</strong></span></div>
    <div>${icon('reports')}<span>Tahmini değer<strong>${money(stockValue(v))}</strong></span></div>
    <div>${icon('garage')}<span>Stok süresi<strong>${state.day-v.day} gün</strong></span></div></div>
  ${v.auction?block('Stok ihalesi',row('Alt sınır',money(v.auction.minimum))+row('Kapanış',G.dayLabel(v.auction.due))):pressure.discount?block('Stok yaşlanması',
    row('Piyasa alıcılarının fiyat baskısı','%'+(pressure.discount*100).toLocaleString('tr-TR',{maximumFractionDigits:1}))+    `<div class="button-group">${v.ad?button('İlan fiyatını düşür','revise'):''}${!v.repair?button('Stok ihalesine çıkar','stockAuction','primary'):''}</div>`):''}
  ${orders.length?block('Uygun müşteri siparişleri',orders.map(o=>row(o.name+' · '+G.dayLabel(o.due),
    v.quality>=1&&!v.repair&&!v.auction?button('Teslim et · '+money(o.budget),'deliver:'+v.id+':'+o.id,'primary'):'Onarım tamamlanmalı')).join('')):''}
  <div class="detailgrid"><div>${block('Araç dosyası',`${image(c)}${row('Alış',money(v.price))}${row('Ekspertiz ve araştırma',money(v.inspection))}${row('Onarım',money(v.repairs))}${row('İlan gideri',money(v.listingFee))}${row('Stokta geçen süre',(state.day-v.day)+' gün')}${row('Kusur',v.known?G.checks[c.issue]:'Satın alımdan sonra teşhis edilebilir')}${row('Onarım kapsamı','%'+Math.round(v.quality*100))}${v.warrantyUntil>=state.day?row('Garanti sonu',G.dayLabel(v.warrantyUntil)):''}`)}
  ${block('Onarım',v.auction?'<p>İhale kapanınca servis emri açılabilir.</p>':v.repair?row('Bitmemiş işlem · '+v.repair.plan,G.dayLabel(v.repair.due))+(v.repair.shop?row('Servis',G.workshops[v.repair.shop].name):''):v.quality>=1?'<p>Onarım tamamlandı. Varsa geçmiş hasar kaydı araç dosyasında kalır.</p>':
    `${!v.known?'<p>Servis ön tanısı · '+G.checks[c.issue]+'</p>':''}${Object.keys(G.repairPlans).filter(p=>G.repairPlans[p][2]>v.quality).map(p=>{const [, ,quality]=G.repairPrice(v,p);return row(p+' · %'+quality*100,button('Servis seç','repair:'+p))}).join('')}`)}
  </div><div>${block('Satış ilanı',`${v.repair?'<p class="notice">Onarım tamamlanana kadar satış onaylanamaz.</p>':''}${v.ad?row('İlan fiyatı',money(v.ad.ask))+row('Fotoğraf paketi',esc(v.ad.package))+row('Hasar açıklaması',v.ad.disclosed?'Beyan edildi':'Beyan eklenmedi')+`<p>${esc(v.ad.description)}</p>`:''}
  ${v.auction?'':button(v.ad?'İlanı düzenle':'İlan hazırla','listcar','primary')}`)}
  ${block('Alıcı teklifleri',v.offers.map(o=>`<div class="quote">${row(esc(o.name),money(o.price))}${o.reply?`<p>${esc(o.reply)}</p>`:''}<div class="button-group">${o.countered?'':button('Karşı teklif','counter:'+o.id)}${button('Satışı onayla','sell:'+o.id,'primary')}</div></div>`).join('')||'<p>İlan yayına girdikten sonra oyun günlerini ilerlet.</p>')}</div></div>`;
}
function messages(){
  return `<div class="heading"><div><h1>Mesajlar</h1><p>Satıcı görüşmeleri ve alıcı teklifleri.</p></div></div>${button('Müşteri siparişlerini aç','ordersLink','primary')}${block('Görüşmeler',Object.entries(state.threads).map(([id,t])=>row(carName(G.listings[id-1]),button(t.chat.length+' mesaj','car:'+id))).join('')||'<p>İlan detayından satıcıya soru sorabilirsin.</p>')}${block('Alıcılar',state.inventory.filter(v=>v.offers.length).map(v=>row(carName(G.listings[v.car-1]),button(v.offers.length+' teklif','stock:'+v.id))).join('')||'<p>Bekleyen alıcı teklifi yok.</p>')}`;
}
const loanDescriptions={
  standard:'Haftalık taksitle işletme nakdi',
  stock:'Stoktaki aracı teminat göster',
  overdraft:'Üç oyun günlük nakit desteği'
};
function bankOverview(){
  const exposure=state.loans.reduce((sum,l)=>sum+l.principal,0);
  const limit=G.quote(state,'standard',0,4).limit;
  const scoreTone=state.score>=70?'positive':state.score>=40?'warm':'warning';
  return `<section class="bank-instrument"><div class="credit-meter ${scoreTone}" style="--score:${state.score}%">
    <div><b>${state.score}</b><small>Kredi notu</small></div></div>
    <div class="bank-limit"><span class="eyebrow">İŞLETME KREDİSİ</span><strong>${money(limit)}</strong><small>Hesaplanan üst limit</small></div>
    <div class="bank-numbers"><div><small>Kalan anapara</small><b>${money(exposure)}</b></div><div><small>Açık kredi</small><b>${state.loans.length}</b></div></div>
    ${button('Kredileri gör','bank:credit','secondary')}</section>`;
}
function loanDialog(kind){
  const rev=state.rev;
  const max=G.quote(state,kind,0,4).limit;
  const initial=Math.min(max||100000,kind==='overdraft'?30000:100000);
  const term=kind==='overdraft'?'<p>Vade · 3 oyun günü</p>':select('Haftalık taksit','term',[[2,'2 taksit'],[4,'4 taksit'],[6,'6 taksit']],4);
  const collateral=kind==='stock'?select('Teminat aracı','vehicle',[['','Araç seç'],...state.inventory.map(v=>[v.id,carName(G.listings[v.car-1])])]):'';
  showDialog(kinds[kind],`<div class="finance-layout"><div class="finance-form"><p>${loanDescriptions[kind]}</p>
    ${field('Kredi tutarı (TL)','amount',initial)}<label>Tutarı ayarla<input name="slider" type="range" min="1" max="${max||initial}" value="${initial}" step="1"></label>
    ${term}${collateral}</div><div class="finance-summary" data-loan-preview></div></div>`,{
    wide:true,label:'Krediyi kullan',callback:data=>act({type:'borrow',kind,amount:Number(data.amount),term:Number(data.term||2),vehicle:data.vehicle},rev)
  });
  const form=modal.querySelector('form');
  function update(event){
    if(event?.target.name==='slider')form.elements.amount.value=form.elements.slider.value;
    const amount=Number(form.elements.amount.value);
    const q=G.quote(state,kind,amount,Number(form.elements.term?.value||2),form.elements.vehicle?.value);
    form.elements.slider.max=Math.max(1,q.limit);
    form.elements.slider.value=Math.min(q.limit,amount);
    form.querySelector('button[type=submit]').disabled=Boolean(q.rejection)||amount<1;
    const first=q.schedule[0];
    form.querySelector('[data-loan-preview]').innerHTML=`
      <div class="finance-head"><small>Toplam geri ödeme</small><strong>${money(q.total)}</strong></div>
      ${row('Güncel limit',money(q.limit))}
      ${row('Dönem faizi','%'+(q.rate*100).toLocaleString('tr-TR',{maximumFractionDigits:2}))}
      ${row('Masraf',money(q.fee))}
      ${row('Kasaya geçecek',money(amount-q.fee))}
      ${row('İlk taksit · '+G.dayLabel(first.due),money(first.principal+first.interest))}
      <details><summary>Taksit planı</summary>${q.schedule.map(x=>row(G.dayLabel(x.due),money(x.principal+x.interest))).join('')}</details>
      ${q.rejection?`<p class="notice">${esc(q.rejection)}</p>`:''}`;
  }
  form.addEventListener('input',update);
  update();
}
function listingDialog(v){
  const car=G.listings[v.car-1], value=stockValue(v), rev=state.rev;
  const options=[['Hızlı satış',.94,'Daha düşük fiyat'],['Dengeli',1,'Tahmini piyasa'],['Yüksek marj',1.09,'Daha yüksek fiyat']];
  showDialog('Satış ilanı · '+carName(car),`<div class="finance-layout">
    <div class="finance-form">${field('İlan fiyatı (TL)','amount',v.ad?.ask||value)}
    <div class="price-options">${options.map(([label,ratio,note])=>{
      const amount=Math.round(value*ratio/1000)*1000;
      return `<button type="button" data-price="${amount}"><b>${label}</b><strong>${money(amount)}</strong><small>${note}</small></button>`;
    }).join('')}</div>
    <label>Açıklama<textarea name="description" maxlength="500">${esc(v.ad?.description)}</textarea></label></div>
    <div class="finance-summary"><div class="finance-head"><small>Bu fiyata satılırsa araç sonucu</small><strong data-profit></strong></div>
    ${row('Tahmini piyasa',money(value))}${row('Mevcut araç maliyeti',money(stockCost(v)))}
    ${select('Fotoğraf paketi','package',Object.keys(G.packages).map(p=>[p,p+' · '+money(G.listingPrice(state,p))]),v.ad?.package)}
    <label class="check"><input name="disclosed" type="checkbox" ${v.ad?.disclosed?'checked':''}> Mevcut kusuru ve geçmiş hasarı ilanda belirt</label>
    ${v.known?`<p>${icon('inspect')} Dosyada kayıtlı bulgu · ${G.checks[car.issue]}</p>`:''}</div></div>`,
    {wide:true,label:'Yayınla',callback:d=>act({type:'list',id:v.id,amount:Number(d.amount),package:d.package,description:d.description,disclosed:d.disclosed==='on'},rev)});
  const form=modal.querySelector('form');
  function update(){
    const amount=Number(form.elements.amount.value);
    const profit=amount-stockCost(v)-G.listingPrice(state,form.elements.package.value);
    const output=form.querySelector('[data-profit]');
    output.className=profit>=0?'positive':'warning';
    output.textContent=(profit>0?'+':'')+money(profit);
    form.querySelector('button[type=submit]').disabled=amount<1;
    form.querySelectorAll('[data-price]').forEach(choice=>choice.setAttribute('aria-pressed',String(Number(choice.dataset.price)===amount)));
  }
  form.addEventListener('input',update);
  form.addEventListener('change',update);
  form.addEventListener('click',event=>{
    const choice=event.target.closest('[data-price]');
    if(!choice)return;
    form.elements.amount.value=choice.dataset.price;
    update();
  });
  update();
}
function bank(){
  const tabs=[['overview','Hesaplar'],['credit','Krediler'],['ledger','Hareketler']];
  return `<div class="heading"><div><h1>Banka</h1><p>Kredi notu ${state.score}/100 · ${state.paid} başarılı ödeme</p></div>
  <div class="tabs">${tabs.map(([k,n])=>button(n,'bank:'+k,bankTab===k?'selected':'')).join('')}</div></div>`
  + (bankTab==='ledger'?block('Hesap hareketleri',state.ledger.map(x=>row('Gün '+x.day+' · '+esc(x.label),money(x.amount))).join('')||'<p>Henüz işlem yok.</p>'):
  bankTab==='credit'?`<div class="credit-products">${Object.entries(kinds).map(([k,n])=>`<button type="button" class="credit-product" data-act="loan:${k}">${icon(k==='stock'?'garage':k==='overdraft'?'wallet':'bank')}<span><b>${n}</b><small>${loanDescriptions[k]}</small></span>${icon('arrow')}</button>`).join('')}</div>
  ${block('Açık krediler',state.loans.map(l=>`<div class="quote"><h3>${kinds[l.kind]}</h3>${row('Kalan anapara',money(l.principal))}
  ${l.vehicle?row('Teminat',carName(G.listings[state.inventory.find(v=>v.id===l.vehicle).car-1])):''}
  ${l.schedule.map(x=>row(G.dayLabel(x.due),money(x.principal)+' anapara · '+money(x.interest)+' faiz')).join('')}
  ${l.late?row('Gecikme bedeli',money(l.penalty)):l.schedule[0].due<=state.day?row('Durum','Ek süre · '+G.dayLabel(l.schedule[0].due+2)):''}
  <div class="button-group">${button('Taksiti öde','pay:'+l.id)}${button('Erken kapat','close:'+l.id)}
  ${button('Otomatik ödeme '+(l.auto?'açık':'kapalı'),'auto:'+l.id)}${l.late&&!l.restructured?button('Yapılandır','restructure:'+l.id):''}</div></div>`).join('')||'<p>Açık kredi bulunmuyor.</p>')}`:
  `${bankOverview()}<div class="detailgrid"><div>${block('Kasa ve vadesiz',row('Kasa',money(state.cash))+row('Vadesiz hesap',money(state.checking))+(G.held(state)?row('İhale için ayrılan',money(G.held(state))):'')+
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
  const [cmd,arg,extra]=hit.dataset.act.split(':');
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
    case 'ordersLink':navigate(()=>{screen='market';detail=null;sub='orders'},true);break;
    case 'orderSearch':{
      const o=G.activeOrders(state).find(x=>x.id===arg);
      if(!o)break;
      navigate(()=>{filters={model:o.model||'',year:o.minYear,km:o.maxKm,price:o.budget,gear:o.gear,segment:o.segment};sub='list';detail=null},true);break;
    }
    case 'compare':{
      const id=Number(arg);
      compared=compared.filter(id=>G.visibleListing(state,G.listings[id-1]));
      if(compared.includes(id))compared=compared.filter(x=>x!==id);
      else if(compared.length<3)compared.push(id);
      else {notify('En fazla üç araç karşılaştırılabilir.');break}
      render();break;
    }
    case 'visit':{
      const t=G.tips.find(x=>x.id===arg);
      if(!t)break;
      const rev=state.rev;
      showDialog('İhbar ziyareti',row('Kasadan ödenecek',money(t.fee))+`<p>${esc(t.hint)}</p>`,{
        label:'Ziyareti onayla',callback:()=>{
          if(!act({type:'visitTip',id:arg},rev))return false;
          showDialog('Ziyaret sonucu',`<p>${state.tipResults[arg].found?'Satıcı hâlâ araçla ilgilenen alıcı arıyor. İhbarlardan ilanı açabilirsin.':'Araç daha önce satılmış. Yol masrafı ödendi.'}</p>`);
          return false;
        }
      });break;
    }
    case 'deliver':{
      const vehicle=state.inventory.find(x=>x.id===arg);
      const o=G.activeOrders(state).find(x=>x.id===extra);
      if(!vehicle||!o)break;
      const debt=G.securedPayoff(state,vehicle);
      transact('Sipariş teslimi · '+o.name,row('Araç',carName(G.listings[vehicle.car-1]))+
        row('Satış bedeli',money(o.budget))+row('Kapanacak teminat',money(debt))+row('Kalan nakit',money(o.budget-debt))+
        '<p>Müşteriye bilinen kusurlar ve araç geçmişi açıklanır.</p>',{type:'deliverOrder',id:arg,order:extra});break;
    }
    case 'revise':{
      if(!v?.ad)break;
      confirm('İlan fiyatını düşür',row('Güncel fiyat',money(v.ad.ask))+field('Yeni fiyat (TL)','amount',Math.round(v.ad.ask*.95))+
        '<p>Mevcut paket korunur. Yeni ilan masrafı alınmaz.</p>',(d,rev)=>act({type:'revisePrice',id:v.id,amount:Number(d.amount)},rev));break;
    }
    case 'stockAuction':{
      if(!v)break;
      const q=G.stockAuctionQuote(state,v);
      confirm('Stok ihalesine çıkar',row('Tahmini ihale teklifi',money(q.guide))+row('Katılım gideri',money(q.fee))+
        row('Kapanış',G.dayLabel(q.due))+row('Kapanacak teminat',money(q.debt))+
        field('Satış alt sınırı (TL)','amount',Math.max(q.debt,Math.round(q.guide*.95)))+
        '<p>Alt sınır karşılanırsa araç kapanışta satılır. Katılım gideri teklif gelmese de ödenir.</p>',
        (d,rev)=>act({type:'stockAuction',id:v.id,amount:Number(d.amount)},rev),'İhaleyi başlat');break;
    }
    case 'end':endDay();break;
    case 'incidents':incidentsDialog();break;
    case 'incident':openIncident(arg);break;
    case 'clearFilters':navigate(()=>{filters={}});break;
    case 'filters':confirm('İlan filtreleri',field('Marka','brand',filters.brand,'text')+field('Model','model',filters.model,'text')+
      field('En düşük model yılı','year',filters.year)+field('En yüksek kilometre','km',filters.km)+field('En yüksek fiyat (TL)','price',filters.price)+
      select('Bölge','region',[['','Tümü'],...Array.from(new Set(G.listings.map(c=>c.region))).map(x=>[x,x])],filters.region)+
      select('Segment','segment',[['','Tümü'],...Array.from(new Set(G.listings.map(c=>c.segment))).map(x=>[x,x])],filters.segment)+
      select('Vites','gear',[['','Tümü'],['Otomatik','Otomatik'],['Manuel','Manuel']],filters.gear)+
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
      const choices=Object.entries(G.workshops).map(([id,shop])=>{
        const [cost,days,quality]=G.repairPrice(v,arg,id);
        return `<label class="service-choice"><input type="radio" name="shop" value="${id}" ${id==='local'?'checked':''}><span><b>${shop.name}</b><small>${days} gün · %${quality*100} onarım kapsamı</small><small>${shop.warranty?shop.warranty+' gün tekrar arıza garantisi':'Garanti yok'}</small></span><strong>${money(cost)}</strong></label>`;
      }).join('');
      confirm(arg+' onarım · servis seçimi',choices,
        (d,rev)=>act({type:'repair',id:v.id,plan:arg,shop:d.shop},rev),'Servisi onayla');break;
    }
    case 'listcar':listingDialog(v);break;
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
    case 'loan':loanDialog(arg);break;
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
