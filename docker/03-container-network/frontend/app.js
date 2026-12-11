const products = document.querySelector("#products");
const statusMessage = document.querySelector("#status");
const currency = new Intl.NumberFormat("uk-UA", {
    style: "currency",
    currency: "UAH",
    maximumFractionDigits: 0,
});

async function loadProducts() {
    try {
        const response = await fetch("/api/products");
        if (!response.ok) {
            throw new Error("HTTP " + response.status);
        }

        const items = await response.json();
        for (const item of items) {
            const row = document.createElement("li");
            const name = document.createElement("span");
            const price = document.createElement("span");
            name.textContent = item.name;
            price.textContent = currency.format(item.price_uah);
            row.append(name, price);
            products.append(row);
        }

        statusMessage.textContent = items.length ? "" : "У каталозі поки немає товарів.";
    } catch {
        statusMessage.textContent = "Не вдалося завантажити каталог.";
    }
}

loadProducts();
