'use strict';

const Effects = (() => {
  const motion = matchMedia('(prefers-reduced-motion: reduce)');
  const soundKey = 'galeri-defteri-sfx';
  let audio;
  const dialogExits=new WeakMap();
  let muted = localStorage.getItem(soundKey) === 'off';
  const drawings = {
    market:'<circle cx="10.5" cy="10.5" r="5.5"/><path d="m15 15 5 5"/>',
    garage:'<path d="M3 20V8l9-5 9 5v12M7 20v-8h10v8M7 16h10M3 20h18"/>',
    messages:'<path d="M20 11a7 7 0 0 1-7 7H9l-5 3 1.5-5A7 7 0 0 1 11 4h2a7 7 0 0 1 7 7Z"/><path d="M8 11h8"/>',
    bank:'<path d="m3 9 9-5 9 5M3 10h18M6 10v8m6-8v8m6-8v8M3 20h18"/>',
    reports:'<path d="M5 4h11l3 3v13H5zM8 16l3-4 3 2 2-4"/>',
    calendar:'<rect x="4" y="6" width="16" height="14" rx="2"/><path d="M8 4v4m8-4v4M4 11h16m-11 5h6m-2-2 2 2-2 2"/>',
    check:'<path d="m5 12 4 4L19 6"/>',
    paint:'<path d="M4 5h13v6H4zm13 3h3v6h-7v6"/>',
    replace:'<path d="M4 8h15l-3-3m4 11H5l3 3"/>',
    dash:'<path d="M7 12h10"/>',
    sound:'<path d="M4 10v4h4l4 4V6l-4 4zm12-2a5 5 0 0 1 0 8m2-10a8 8 0 0 1 0 12"/>',
    mute:'<path d="M4 10v4h4l4 4V6l-4 4zm12 0 5 5m0-5-5 5"/>',
    sun:'<circle cx="12" cy="12" r="4"/><path d="M12 2v3m0 14v3M2 12h3m14 0h3M5 5l2 2m10 10 2 2m0-14-2 2M7 17l-2 2"/>',
    moon:'<path d="M20 15A8 8 0 0 1 9 4a8.5 8.5 0 1 0 11 11Z"/>',
    close:'<path d="m6 6 12 12M18 6 6 18"/>',
    funnel:'<path d="M4 5h16l-6 7v6l-4 2v-8z"/>',
    inspect:'<path d="M4 4h10v16H4zM7 8h4m-4 4h3"/><circle cx="16" cy="14" r="3"/><path d="m18 16 3 3"/>',
    offer:'<path d="M4 12 20 5l-5 15-4-6zM11 14l9-9"/>',
    wallet:'<path d="M19 8H5V6l12-3 2 5Zm1 0v12H4V8zm0 4h-5v4h5"/>',
    arrow:'<path d="M4 12h15m-6-6 6 6-6 6"/>',
    turn:'<path d="M20 12H5m6-6-6 6 6 6"/>',
    lock:'<rect x="5" y="10" width="14" height="10" rx="2"/><path d="M8 10V7a4 4 0 0 1 8 0v3m-4 4v3"/>',
    cloud:'<path d="M5 15a4 4 0 0 1 0-8 5 5 0 0 1 9-2 4 4 0 1 1 3 7M8 14l-2 4m7-4-2 4m7-4-2 4"/>',
    alert:'<path d="M11 4h2l8 14-1 2H4l-1-2 8-14zm1 5v4m0 3h.01"/>',
    wrench:'<path d="M14 8a5 5 0 0 0-6 6l-4 4 2 2 5-5a5 5 0 0 0 6-6l-3 3-2-2z"/>'
  };

  function icon(name) {
    return drawings[name] ? `<svg class="symbol" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${drawings[name]}</svg>` : '';
  }

  function tap() {
    if (muted) return;
    try {
      const Audio = window.AudioContext || window.webkitAudioContext;
      if (!Audio) return;
      audio ||= new Audio();
      const play = () => {
        const oscillator = audio.createOscillator();
        const envelope = audio.createGain();
        const now = audio.currentTime;
        oscillator.type = 'sine';
        oscillator.frequency.setValueAtTime(650, now);
        oscillator.frequency.exponentialRampToValueAtTime(320, now + .038);
        envelope.gain.setValueAtTime(.001, now);
        envelope.gain.exponentialRampToValueAtTime(.105, now + .006);
        envelope.gain.exponentialRampToValueAtTime(.001, now + .06);
        oscillator.connect(envelope).connect(audio.destination);
        oscillator.start(now);
        oscillator.stop(now + .063);
      };
      if (audio.state !== 'running') audio.resume().then(play).catch(() => {});
      else play();
    } catch {
      // Keep touch interaction available when the browser has no audio output.
    }
  }

  function toggleSound() {
    muted = !muted;
    localStorage.setItem(soundKey, muted ? 'off' : 'on');
    if (!muted) tap();
  }

  function pulse(event, control) {
    if (motion.matches) return;
    const box = control.getBoundingClientRect();
    const dot = document.createElement('span');
    dot.className = 'touch-pulse';
    dot.style.left = `${event.clientX || box.left + box.width / 2}px`;
    dot.style.top = `${event.clientY || box.top + box.height / 2}px`;
    const host = control.closest('dialog') || document.body;
    host.append(dot);
    dot.addEventListener('animationend', () => dot.remove(), {once:true});
  }

  document.addEventListener('pointerdown', event => {
    const control = event.target.closest('button:not(:disabled), select, input, textarea');
    if (!control || event.button !== 0) return;
    pulse(event, control);
  }, true);
  document.addEventListener('click', event => {
    const control = event.target.closest('button:not(:disabled), select, input, textarea');
    if (!control || (muted && control.dataset.act==='sound')) return;
    tap();
    if (event.detail === 0) pulse(event, control);
  }, true);

  function animate(element, frames, duration) {
    return element.animate(frames, {
      duration:motion.matches ? 1 : duration,
      easing:'cubic-bezier(.2,.74,.28,1)',
      fill:'both'
    });
  }

  function enterDialog(modal, replacing) {
    const target = replacing ? modal.firstElementChild : modal;
    const fade = animate(target, [
      {opacity:0, transform:replacing ? 'translateY(7px)' : 'translateY(16px) scale(.955)'},
      {opacity:1, transform:'none'}
    ], replacing ? 190 : 260);
    fade.onfinish = () => fade.cancel();
  }

  function cancelExit(modal) {
    const fade=dialogExits.get(modal);
    if(!fade)return;
    fade.cancel();
    dialogExits.delete(modal);
    modal.classList.remove('closing');
  }

  function exitDialog(modal) {
    if (!modal.open || modal.classList.contains('closing')) return;
    modal.classList.add('closing');
    const fade = animate(modal, [
      {opacity:1, transform:'none'},
      {opacity:0, transform:'translateY(14px) scale(.96)'}
    ], 205);
    dialogExits.set(modal,fade);
    fade.onfinish = () => {
      dialogExits.delete(modal);
      modal.close();
      fade.cancel();
      modal.classList.remove('closing');
    };
  }

  return {icon, enterDialog, exitDialog, cancelExit, toggleSound, isMuted:() => muted};
})();
