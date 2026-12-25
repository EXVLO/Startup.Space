// The startup page's media viewer. Clicking a thumbnail or an arrow shows that photo or video in the big stage.
// Clicking the big picture opens it full screen, with arrows, an X, and the keyboard (Escape, left, right).
// Without JavaScript, the first item stays in the stage.
document.querySelectorAll("[data-media-viewer]").forEach((viewer) => {
    const stage = viewer.querySelector("[data-viewer-stage]");
    const strip = viewer.querySelector("[data-viewer-strip]");
    const thumbs = strip ? [...strip.querySelectorAll(".lp-viewer-thumb")] : [];
    const first = stage.firstElementChild;
    const items = thumbs.length > 0
        ? thumbs.map((t) => ({ type: t.dataset.type, src: t.dataset.src, label: t.dataset.label || "" }))
        : [{ type: first.tagName === "VIDEO" ? "video" : "image", src: first.getAttribute("src"), label: first.getAttribute("alt") || "" }];
    let current = 0;
    let lightbox = null;

    function create(item, inLightbox) {
        if (item.type === "video") {
            const video = document.createElement("video");
            video.controls = true;
            video.preload = "metadata";
            video.src = item.src;
            return video;
        }

        const image = document.createElement("img");
        image.alt = item.label;
        image.src = item.src;
        if (!inLightbox) {
            image.addEventListener("click", openLightbox);
        }

        return image;
    }

    function show(index) {
        current = (index + items.length) % items.length;
        thumbs.forEach((t, i) => {
            t.classList.toggle("is-active", i === current);
            t.setAttribute("aria-pressed", i === current ? "true" : "false");
        });
        stage.replaceChildren(create(items[current], false));
        thumbs[current]?.scrollIntoView({ block: "nearest", inline: "nearest", behavior: "smooth" });
        if (lightbox) {
            lightbox.content.replaceChildren(create(items[current], true));
        }
    }

    function openLightbox() {
        const overlay = document.createElement("div");
        overlay.className = "lp-lightbox";
        overlay.setAttribute("role", "dialog");
        overlay.setAttribute("aria-modal", "true");
        overlay.innerHTML = `
            <button type="button" class="lp-lightbox-close" aria-label="Close">&times;</button>
            <button type="button" class="lp-lightbox-arrow is-prev" aria-label="Previous">&#8249;</button>
            <div class="lp-lightbox-content"></div>
            <button type="button" class="lp-lightbox-arrow is-next" aria-label="Next">&#8250;</button>`;
        const content = overlay.querySelector(".lp-lightbox-content");
        overlay.querySelector(".lp-lightbox-close").addEventListener("click", closeLightbox);
        overlay.querySelector(".is-prev").addEventListener("click", () => show(current - 1));
        overlay.querySelector(".is-next").addEventListener("click", () => show(current + 1));
        overlay.addEventListener("click", (event) => {
            if (event.target === overlay || event.target === content) {
                closeLightbox();
            }
        });
        if (items.length < 2) {
            overlay.querySelectorAll(".lp-lightbox-arrow").forEach((b) => b.remove());
        }

        document.body.appendChild(overlay);
        document.body.classList.add("lp-no-scroll");
        lightbox = { overlay, content };
        content.replaceChildren(create(items[current], true));
        document.addEventListener("keydown", onLightboxKey);
        overlay.querySelector(".lp-lightbox-close").focus();
    }

    function closeLightbox() {
        if (!lightbox) {
            return;
        }

        lightbox.overlay.remove();
        lightbox = null;
        document.body.classList.remove("lp-no-scroll");
        document.removeEventListener("keydown", onLightboxKey);
    }

    function onLightboxKey(event) {
        if (event.key === "Escape") {
            closeLightbox();
        } else if (event.key === "ArrowLeft") {
            show(current - 1);
        } else if (event.key === "ArrowRight") {
            show(current + 1);
        }
    }

    if (first && first.tagName === "IMG") {
        first.addEventListener("click", openLightbox);
    }

    thumbs.forEach((thumb, i) => thumb.addEventListener("click", () => show(i)));

    viewer.querySelectorAll("[data-viewer-step]").forEach((button) => {
        button.addEventListener("click", () => show(current + Number(button.dataset.viewerStep)));
    });
});
