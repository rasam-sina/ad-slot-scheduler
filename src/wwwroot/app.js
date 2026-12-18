const el = id => document.getElementById(id);
let request = 0;

async function query(path, body, render) {
  const id = ++request;
  try {
    const response = await fetch(path, body === null ? {} : {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });
    const data = await response.json().catch(() => null);
    if (id !== request) return;
    if (!response.ok) throw new Error(data?.error ?? 'Check the input values.');
    el('error').textContent = '';
    render(data);
  } catch (error) {
    if (id === request) el('error').textContent = error.message;
  }
}

const campaigns = [
  ['Studio', 8, 4, 4], ['Market', 9, 3, 5], ['Field notes', 10, 4, 3],
  ['Orbit', 12, 3, 2], ['Paper', 14, 3, 2], ['Transit', 16, 4, 1]
].map(([name, earliest, duration, priority]) => ({ name, earliest, duration, priority }));
const colors = ['#ffc9a9', '#acc6f5', '#b9e2d5', '#d2c3ef', '#f4da89', '#ffc0cb'];
const clock = hour => String(hour).padStart(2, '0') + ':00';

function part(tag, text, className = '') {
  const node = document.createElement(tag);
  node.textContent = text;
  node.className = className;
  return node;
}
function refresh() {
  const hour = Number(el('hour').value);
  const capacity = Number(el('capacity').value);
  el('time').textContent = clock(hour);
  el('step').textContent = hour === 20 ? 'Rewind' : 'Next hour →';
  query('/schedule', { capacity, hour, campaigns }, plan => {
    const board = el('board');
    board.style.gridTemplateRows = 'repeat(' + capacity + ',50px)';
    board.replaceChildren();
    for (let h = 8; h < 20; h++) {
      const tick = part('span', clock(h), 'tick');
      tick.style.left = (h - 8) * 100 / 12 + '%';
      board.append(tick);
    }
    for (const p of plan.placements) {
      const slot = part('div', p.name, 'slot');
      slot.append(part('span', ' · ' + (p.end - p.start) + 'h'));
      slot.style.gridColumn = (p.start - 7) + ' / ' + (p.end - 7);
      slot.style.gridRow = p.lane + 1;
      slot.style.background = colors[campaigns.findIndex(c => c.name === p.name)];
      slot.title = p.name + ' · ' + clock(p.start) + ' – ' + clock(p.end);
      board.append(slot);
    }
    const marker = part('div', '', 'playhead');
    marker.style.left = 'min(calc(100% - 3px), ' + (hour - 8) * 100 / 12 + '%)';
    board.append(marker);
    el('waiting').textContent = plan.waiting.length ? 'Waiting for capacity · ' + plan.waiting.join(', ')
      : 'All campaigns fit before 20:00.';
    el('count').textContent = plan.events.length + ' events';
    el('events').replaceChildren(...plan.events.reverse().map(event => {
      const row = part('div', '', 'row line');
      row.append(part('span', clock(event.hour)), part('b', event.name), part('strong', event.action));
      return row;
    }));
  });
}
campaigns.forEach((c, i) => {
  const row = part('label', '', 'row line');
  row.style.setProperty('--swatch', colors[i]);
  const select = document.createElement('select');
  for (let n = 1; n <= 5; n++) select.add(new Option(n, n));
  select.value = c.priority;
  select.onchange = () => { c.priority = Number(select.value); refresh(); };
  row.append(part('b', c.name), part('span', 'From ' + clock(c.earliest)), select);
  el('campaigns').append(row);
});
el('capacity').onchange = el('hour').oninput = refresh;
el('step').onclick = () => {
  const hour = Number(el('hour').value);
  el('hour').value = hour === 20 ? 8 : hour + 1;
  refresh();
};
refresh();
