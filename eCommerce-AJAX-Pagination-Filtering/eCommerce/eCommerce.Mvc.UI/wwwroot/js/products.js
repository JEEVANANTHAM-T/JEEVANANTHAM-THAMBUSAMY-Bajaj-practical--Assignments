(() => {
    const pageRoot = document.getElementById("productsPage");
    if (!pageRoot) return;

    const productsUrl = pageRoot.dataset.productsUrl;
    const detailsUrl = pageRoot.dataset.detailsUrl;
    const cartUrl = pageRoot.dataset.cartUrl;
    const productList = document.getElementById("productList");
    const pagination = document.getElementById("pagination");
    const resultCount = document.getElementById("resultCount");
    const loadingMessage = document.getElementById("loadingMessage");
    const emptyMessage = document.getElementById("emptyMessage");

    const searchTerm = document.getElementById("searchTerm");
    const categoryId = document.getElementById("categoryId");
    const minPrice = document.getElementById("minPrice");
    const maxPrice = document.getElementById("maxPrice");   
    const sortOrder = document.getElementById("sortOrder");
    const pageSize = document.getElementById("pageSize");

    let currentPage = 1;
    let debounceTimer;

    function addQueryParameters(url) {
        const query = new URLSearchParams({
            searchTerm: searchTerm.value.trim(),
            categoryId: categoryId.value,
            minPrice: minPrice.value,
            maxPrice: maxPrice.value,
            sortOrder: sortOrder.value,
            page: currentPage,
            pageSize: pageSize.value
        });
        return `${url}?${query.toString()}`;
    }

    // Safely encode text before placing it in HTML.
    function escapeHtml(value) {
        return String(value ?? "").replace(/[&<>"']/g, character => ({
            "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
        })[character]);
    }

    function renderProducts(products) {
        productList.innerHTML = products.map(product => {
            const image = product.imageUrl
                ? `<img src="${escapeHtml(product.imageUrl)}" class="card-img-top" alt="${escapeHtml(product.productName)}" style="height:220px;object-fit:contain;padding:12px" />`
                : `<div class="bg-light d-flex align-items-center justify-content-center" style="height:220px">No image</div>`;
            const price = Number(product.unitPrice || 0);
            const discount = Number(product.discount || 0);
            const sellingPrice = price * (1 - discount / 100);
            const priceHtml = discount > 0
                ? `<div><strong class="text-success">₹${sellingPrice.toFixed(2)}</strong> <del class="text-muted small">₹${price.toFixed(2)}</del> <span class="badge bg-danger">${discount}% OFF</span></div>`
                : `<strong>₹${price.toFixed(2)}</strong>`;

            return `
                <div class="col-12 col-sm-6 col-lg-3">
                    <div class="card h-100 shadow-sm">
                        ${image}
                        <div class="card-body d-flex flex-column">
                            <h5 class="card-title">${escapeHtml(product.productName)}</h5>
                            <p class="card-text text-muted">${escapeHtml(product.description)}</p>
                            <div class="mb-3">${priceHtml}</div>
                            <div class="mt-auto d-flex flex-wrap gap-2">
                                <a class="btn btn-success btn-sm" href="${detailsUrl}/${product.productId}">Show Details</a>
                                <a class="btn btn-dark btn-sm" href="${cartUrl}?productId=${product.productId}">Add To Cart</a>
                            </div>
                        </div>
                    </div>
                </div>`;
        }).join("");
    }

    function createPageButton(label, page, disabled = false, active = false, ariaLabel = "") {
        const li = document.createElement("li");
        li.className = `page-item${disabled ? " disabled" : ""}${active ? " active" : ""}`;
        const button = document.createElement("button");
        button.type = "button";
        button.className = "page-link";
        button.textContent = label;
        if (ariaLabel) button.setAttribute("aria-label", ariaLabel);
        button.disabled = disabled;
        if (!disabled && !active) {
            button.addEventListener("click", () => {
                currentPage = page;
                loadProducts();
                window.scrollTo({ top: 0, behavior: "smooth" });
            });
        }
        li.appendChild(button);
        return li;
    }

    function renderPagination(current, total) {
        pagination.innerHTML = "";
        if (total <= 1) return;

        pagination.appendChild(createPageButton("Previous", current - 1, current === 1, false, "Previous page"));

        // Display a compact page-number window for large result sets.
        const start = Math.max(1, current - 2);
        const end = Math.min(total, current + 2);
        if (start > 1) {
            pagination.appendChild(createPageButton("1", 1));
            if (start > 2) {
                const dots = document.createElement("li");
                dots.className = "page-item disabled";
                dots.innerHTML = '<span class="page-link">…</span>';
                pagination.appendChild(dots);
            }
        }
        for (let page = start; page <= end; page++) {
            pagination.appendChild(createPageButton(String(page), page, false, page === current));
        }
        if (end < total) {
            if (end < total - 1) {
                const dots = document.createElement("li");
                dots.className = "page-item disabled";
                dots.innerHTML = '<span class="page-link">…</span>';
                pagination.appendChild(dots);
            }
            pagination.appendChild(createPageButton(String(total), total));
        }

        pagination.appendChild(createPageButton("Next", current + 1, current === total, false, "Next page"));
    }

    async function loadProducts() {
        loadingMessage.style.display = "block";
        productList.style.display = "none";
        emptyMessage.style.display = "none";

        try {
            const response = await fetch(addQueryParameters(productsUrl), {
                method: "GET",
                headers: { "Accept": "application/json", "X-Requested-With": "XMLHttpRequest" }
            });
            if (!response.ok) throw new Error(`Request failed: ${response.status}`);

            const data = await response.json();
            renderProducts(data.products);
            renderPagination(data.currentPage, data.totalPages);
            resultCount.textContent = `Showing ${data.products.length} of ${data.totalCount} products`;
            emptyMessage.style.display = data.totalCount === 0 ? "block" : "none";
        } catch (error) {
            console.error("Unable to load products:", error);
            productList.innerHTML = '<div class="col-12"><div class="alert alert-danger">Unable to load products. Please try again.</div></div>';
            resultCount.textContent = "Products could not be loaded.";
        } finally {
            loadingMessage.style.display = "none";
            productList.style.display = "flex";
        }
    }

    function reloadFromFirstPage() {
        currentPage = 1;
        loadProducts();
    }

    searchTerm.addEventListener("input", () => {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(reloadFromFirstPage, 350);
    });
    [categoryId, minPrice, maxPrice, sortOrder, pageSize].forEach(element => {
        element.addEventListener("change", reloadFromFirstPage);
    });

    document.getElementById("clearFilters").addEventListener("click", () => {
        searchTerm.value = "";
        categoryId.value = "0";
        minPrice.value = "";
        maxPrice.value = "";
        sortOrder.value = "default";
        pageSize.value = "8";
        reloadFromFirstPage();
    });

    loadProducts();
})();
