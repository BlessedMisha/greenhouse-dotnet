const api = window.API_URL.replace(/\/$/, "");
const $ = (id) => document.getElementById(id);
$("apiUrl").textContent = api;

const statusNames = { Online: "увімкнено", Offline: "вимкнено", Maintenance: "обслуговування" };

function msg(text, error = false) {
  $("message").textContent = text;
  $("message").className = error ? "error" : "";
}

async function request(path, options = {}) {
  const res = await fetch(api + path, { headers: { "Content-Type": "application/json" }, ...options });
  if (!res.ok) {
    let detail = res.status + " " + res.statusText;
    try { const p = await res.json(); detail = p.title || p.detail || detail; } catch { }
    throw new Error(detail);
  }
  return res.status === 204 ? null : res.json();
}

async function checkHealth() {
  try {
    const h = await request("/health");
    $("health").textContent = "API: " + h.status;
    $("health").className = "badge ok";
  } catch (e) {
    $("health").textContent = "API недоступний";
    $("health").className = "badge bad";
  }
}

function fmt(v) { return v == null ? "–" : Number(v).toFixed(1); }

async function load() {
  const q = $("search").value.trim();
  try {
    const list = await request("/api/devices" + (q ? "?name=" + encodeURIComponent(q) : ""));
    $("devices").innerHTML = "";
    for (const d of list) {
      const tr = document.createElement("tr");
      const online = d.status === "Online";
      tr.innerHTML = `<td></td><td>${d.type === "Sensor" ? "датчик" : "виконавчий"}</td><td></td>
        <td><span class="st ${d.status}">${statusNames[d.status] || d.status}</span></td>
        <td>${fmt(d.last_temperature)}</td><td>${fmt(d.last_humidity)}</td>
        <td><button class="small">${online ? "Вимкнути" : "Увімкнути"}</button>
            <button class="small danger">Видалити</button></td>`;
      tr.children[0].textContent = d.display_name;   // текст користувача – тільки через textContent
      tr.children[2].textContent = d.location;
      const [btnToggle, btnDelete] = tr.querySelectorAll("button");
      btnToggle.onclick = () => setStatus(d.device_id, online ? "Offline" : "Online");
      btnDelete.onclick = () => remove(d.device_id, d.display_name);
      $("devices").appendChild(tr);
    }
    msg(`Знайдено пристроїв: ${list.length}`);
  } catch (e) { msg("Помилка завантаження: " + e.message, true); }
}

async function setStatus(id, status) {
  try { await request(`/api/devices/${id}/status`, { method: "PATCH", body: JSON.stringify({ status }) }); load(); }
  catch (e) { msg("Не вдалося змінити стан: " + e.message, true); }
}

async function remove(id, name) {
  if (!confirm(`Видалити «${name}»?`)) return;
  try { await request(`/api/devices/${id}`, { method: "DELETE" }); load(); }
  catch (e) { msg("Не вдалося видалити: " + e.message, true); }
}

$("addForm").onsubmit = async (ev) => {
  ev.preventDefault();
  const f = new FormData(ev.target);
  try {
    await request("/api/devices", { method: "POST", body: JSON.stringify({
      name: f.get("name"), type: f.get("type"), location: f.get("location") }) });
    ev.target.reset();
    load();
  } catch (e) { msg("Не вдалося додати: " + e.message, true); }
};
$("btnSearch").onclick = load;
$("btnReload").onclick = () => { $("search").value = ""; load(); };

checkHealth();
load();
