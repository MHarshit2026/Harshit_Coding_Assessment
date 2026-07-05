const EXPIRY_THRESHOLD_DAYS = 30;
const LOW_STOCK_THRESHOLD = 10;

const inventoryBody = document.getElementById("inventoryBody");
const ledgerBody = document.getElementById("ledgerBody");
const rowTemplate = document.getElementById("rowTemplate");
const filterBox = document.getElementById("filterBox");
const drugForm = document.getElementById("drugForm");
const formStatus = document.getElementById("formStatus");

initTabs();
refreshInventory();
refreshLedger();

function initTabs() {
  document.querySelectorAll(".tab-btn").forEach((btn) => {
    btn.addEventListener("click", () => {
      document.querySelectorAll(".tab-btn").forEach((b) => b.classList.remove("active"));
      document.querySelectorAll(".tab-panel").forEach((p) => p.classList.remove("active"));

      btn.classList.add("active");
      document.getElementById(btn.dataset.tab).classList.add("active");
    });
  });
}

async function refreshInventory(term = "") {
  const url = term ? `/api/inventory?search=${encodeURIComponent(term)}` : "/api/inventory";
  const drugs = await (await fetch(url)).json();
  renderInventory(drugs);
}

function renderInventory(drugs) {
  inventoryBody.replaceChildren();

  for (const drug of drugs) {
    const row = rowTemplate.content.cloneNode(true);
    const tr = row.querySelector("tr");

    tr.classList.add(...statusClasses(drug));
    row.querySelector(".cell-name").textContent = drug.fullName;
    row.querySelector(".cell-brand").textContent = drug.brand;
    row.querySelector(".cell-expiry").textContent = new Date(drug.expiryDate).toLocaleDateString();
    row.querySelector(".cell-qty").textContent = drug.quantity;
    row.querySelector(".cell-price").textContent = drug.price.toFixed(2);

    row.querySelector(".sell-btn").addEventListener("click", () => recordSale(drug));

    inventoryBody.appendChild(row);
  }
}

function statusClasses(drug) {
  const daysToExpiry = (new Date(drug.expiryDate) - Date.now()) / 86_400_000;
  const classes = [];

  if (daysToExpiry < EXPIRY_THRESHOLD_DAYS) {
    classes.push("expiring");
  }
  if (drug.quantity < LOW_STOCK_THRESHOLD) {
    classes.push("low-stock");
  }

  return classes;
}

async function recordSale(drug) {
  const input = prompt(`Units of "${drug.fullName}" sold:`);
  if (input === null) {
    return;
  }

  const quantitySold = Number(input);
  if (!Number.isInteger(quantitySold) || quantitySold <= 0) {
    alert("Enter a whole number greater than zero.");
    return;
  }

  const response = await fetch("/api/transactions", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ drugId: drug.id, quantitySold }),
  });

  if (!response.ok) {
    alert(`Sale rejected: ${await response.text()}`);
    return;
  }

  await Promise.all([refreshInventory(filterBox.value), refreshLedger()]);
}

async function refreshLedger() {
  const sales = await (await fetch("/api/transactions")).json();
  ledgerBody.replaceChildren();

  for (const sale of sales) {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${sale.drugName}</td>
      <td>${sale.quantitySold}</td>
      <td>${sale.totalPrice.toFixed(2)}</td>
      <td>${new Date(sale.soldAtUtc).toLocaleString()}</td>
    `;
    ledgerBody.appendChild(tr);
  }
}

let filterTimer;
filterBox.addEventListener("input", () => {
  clearTimeout(filterTimer);
  filterTimer = setTimeout(() => refreshInventory(filterBox.value), 250);
});

drugForm.addEventListener("submit", async (event) => {
  event.preventDefault();

  const payload = {
    fullName: document.getElementById("fullName").value,
    brand: document.getElementById("brand").value,
    expiryDate: document.getElementById("expiryDate").value,
    quantity: Number(document.getElementById("quantity").value),
    price: Number(document.getElementById("price").value),
    notes: document.getElementById("notes").value,
  };

  const response = await fetch("/api/inventory", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload),
  });

  if (response.ok) {
    formStatus.textContent = "Drug saved.";
    drugForm.reset();
    await refreshInventory(filterBox.value);
  } else {
    formStatus.textContent = "Could not save drug.";
  }
});
