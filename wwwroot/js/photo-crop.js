// Photo cropper for Views/Shared/_PhotoCrop.cshtml. One chosen file is shown in every frame (a circle, a 4:3 card,
// ...). In each frame, dragging moves the picture and the slider zooms. The chosen part is sent as fractions of the
// picture: X and Size (the part's width) of its width, Y of its height. The server cuts the same part from the upright
// picture (PhotoImage).
document.querySelectorAll("[data-photo-crop]").forEach((root) => {
    const input = root.querySelector("input[type=file]");
    const stage = root.querySelector(".lp-crop-stage");
    const frames = [...root.querySelectorAll("[data-crop-frame]")].map(setUpFrame);
    let objectUrl = null;

    function setUpFrame(element) {
        const view = element.querySelector(".lp-crop-view");
        const image = view.querySelector("img");
        const zoom = element.querySelector("[data-crop-zoom]");
        const fields = {
            x: element.querySelector("[data-crop-x]"),
            y: element.querySelector("[data-crop-y]"),
            size: element.querySelector("[data-crop-size]")
        };
        const state = { width: 0, height: 0, baseScale: 1, scale: 1, left: 0, top: 0, drag: null };

        function render() {
            const viewWidth = view.clientWidth;
            const viewHeight = view.clientHeight;
            state.left = Math.min(0, Math.max(viewWidth - state.width * state.scale, state.left));
            state.top = Math.min(0, Math.max(viewHeight - state.height * state.scale, state.top));
            image.style.width = `${state.width * state.scale}px`;
            image.style.height = `${state.height * state.scale}px`;
            image.style.transform = `translate(${state.left}px, ${state.top}px)`;
            fields.x.value = (-state.left / state.scale / state.width).toFixed(5);
            fields.y.value = (-state.top / state.scale / state.height).toFixed(5);
            fields.size.value = (viewWidth / state.scale / state.width).toFixed(5);
        }

        function load(url, width, height) {
            state.width = width;
            state.height = height;
            const viewWidth = view.clientWidth;
            const viewHeight = view.clientHeight;
            state.baseScale = Math.max(viewWidth / width, viewHeight / height);
            state.scale = state.baseScale;
            state.left = (viewWidth - width * state.scale) / 2;
            state.top = (viewHeight - height * state.scale) / 2;
            zoom.value = "1";
            image.src = url;
            render();
        }

        function clear() {
            fields.x.value = fields.y.value = fields.size.value = "";
        }

        zoom.addEventListener("input", () => {
            const centerX = (view.clientWidth / 2 - state.left) / state.scale;
            const centerY = (view.clientHeight / 2 - state.top) / state.scale;
            state.scale = state.baseScale * parseFloat(zoom.value);
            state.left = view.clientWidth / 2 - centerX * state.scale;
            state.top = view.clientHeight / 2 - centerY * state.scale;
            render();
        });

        view.addEventListener("pointerdown", (event) => {
            state.drag = { x: event.clientX, y: event.clientY, left: state.left, top: state.top };
            view.setPointerCapture(event.pointerId);
        });

        view.addEventListener("pointermove", (event) => {
            if (!state.drag) {
                return;
            }

            state.left = state.drag.left + event.clientX - state.drag.x;
            state.top = state.drag.top + event.clientY - state.drag.y;
            render();
        });

        const stop = () => {
            state.drag = null;
        };
        view.addEventListener("pointerup", stop);
        view.addEventListener("pointercancel", stop);

        return { load, clear };
    }

    function clearAll() {
        stage.hidden = true;
        frames.forEach((frame) => frame.clear());
    }

    input.addEventListener("change", () => {
        if (objectUrl) {
            URL.revokeObjectURL(objectUrl);
            objectUrl = null;
        }

        const file = input.files && input.files[0];
        if (!file || !file.type.startsWith("image/")) {
            clearAll();
            return;
        }

        objectUrl = URL.createObjectURL(file);
        const probe = new Image();
        probe.onload = () => {
            stage.hidden = false;
            frames.forEach((frame) => frame.load(objectUrl, probe.naturalWidth, probe.naturalHeight));
        };
        probe.onerror = clearAll;
        probe.src = objectUrl;
    });
});
