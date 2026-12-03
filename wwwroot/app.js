const roomsContainer = document.querySelector("#rooms");
const roomSelect = document.querySelector("#booking-room");
const bookingForm = document.querySelector("#booking-form");
const bookingButton = document.querySelector("#booking-submit");
const teacherInput = document.querySelector("#teacher");
const startInput = document.querySelector("#start-time");
const endInput = document.querySelector("#end-time");
const filterRoom = document.querySelector("#filter-room");
const filterDate = document.querySelector("#filter-date");
const cancelDialog = document.querySelector("#cancel-booking-dialog");
const cancelDialogDetails = document.querySelector("#cancel-dialog-details");
let rooms = [];
let roomsRequest = 0;
let bookingsRequest = 0;

function element(tag, text, className) {
    const item = document.createElement(tag);
    if (text !== undefined) item.textContent = text;
    if (className) item.className = className;
    return item;
}

function showMessage(id, text, kind) {
    const message = document.querySelector(id);
    message.textContent = text;
    message.className = "message " + kind;
    message.hidden = !text;
}

async function request(url, options = {}) {
    let response;
    try {
        response = await fetch(url, options);
    } catch {
        throw new Error("Сервер недоступен. Проверьте, что приложение запущено.");
    }
    const data = response.status === 204 ? null : await response.json();
    if (!response.ok) {
        let message = data.message || "Не удалось выполнить действие. Попробуйте ещё раз.";
        if (data.errors) message = Object.values(data.errors).flat().join(" ");
        throw new Error(message);
    }
    return data;
}

function fillRoomSelects() {
    for (const room of rooms) {
        roomSelect.append(new Option("Аудитория " + room.number + " · " + room.capacity + " мест", room.id));
        filterRoom.append(new Option("Аудитория " + room.number, room.id));
    }
    bookingButton.disabled = rooms.length === 0;
}

function selectRoom(id) {
    roomSelect.value = String(id);
    for (const card of roomsContainer.children) {
        const selected = card.dataset.roomId === roomSelect.value;
        card.classList.toggle("selected", selected);
        const button = card.querySelector("button");
        button.textContent = selected ? "Выбрана" : "Выбрать";
        button.setAttribute("aria-pressed", String(selected));
    }
}

function createRoomCard(room) {
    const card = element("article", undefined, "room-card");
    card.dataset.roomId = room.id;
    const top = element("div", undefined, "room-top");
    const title = element("h3", room.number, "room-number");
    title.setAttribute("aria-label", "Аудитория " + room.number);
    top.append(title, element("span", room.capacity + " мест", "capacity"));
    const equipment = element("div", undefined, "equipment");
    for (const name of room.equipment.split(",")) equipment.append(element("span", name.trim()));
    const button = element("button", "Выбрать", "button secondary");
    button.type = "button";
    button.setAttribute("aria-label", "Выбрать аудиторию " + room.number);
    button.addEventListener("click", () => {
        selectRoom(room.id);
        teacherInput.focus({ preventScroll: true });
    });
    card.append(top, equipment, button);
    return card;
}

function renderRooms(list) {
    roomsContainer.replaceChildren();
    for (const room of list) roomsContainer.append(createRoomCard(room));
    document.querySelector("#room-count").textContent = "Найдено: " + list.length;
    selectRoom(roomSelect.value);
    showMessage("#rooms-message", list.length ? "" : "Подходящих аудиторий нет. Попробуйте уменьшить число мест.", "info");
}

async function loadRooms() {
    const current = ++roomsRequest;
    const capacity = document.querySelector("#capacity").value;
    const query = capacity ? "?minCapacity=" + encodeURIComponent(capacity) : "";
    roomsContainer.setAttribute("aria-busy", "true");
    try {
        const list = await request("/api/rooms" + query);
        if (current === roomsRequest) renderRooms(list);
    } catch (error) {
        if (current === roomsRequest) showMessage("#rooms-message", error.message, "error");
    } finally {
        if (current === roomsRequest) roomsContainer.setAttribute("aria-busy", "false");
    }
}

function formatDate(value) {
    return new Date(value + "T12:00:00").toLocaleDateString("ru-RU");
}

function roomNumber(id) {
    const room = rooms.find(item => item.id === id);
    return room ? room.number : String(id);
}

function createBookingRow(booking) {
    const row = element("tr");
    const values = [
        ["Аудитория", roomNumber(booking.roomId)],
        ["Дата", formatDate(booking.date)],
        ["Время", booking.startTime + "–" + booking.endTime],
        ["Преподаватель", booking.teacherName]
    ];
    for (const [label, value] of values) {
        const cell = element("td", value);
        cell.dataset.label = label;
        if (label === "Время") cell.className = "time-cell";
        row.append(cell);
    }
    const actions = element("td", undefined, "cancel-cell");
    const cancel = element("button", "Отменить", "cancel-button");
    cancel.type = "button";
    cancel.setAttribute("aria-label", "Отменить бронь аудитории " + roomNumber(booking.roomId) + " на " + booking.startTime);
    cancel.addEventListener("click", () => cancelBooking(booking, cancel));
    actions.append(cancel);
    row.append(actions);
    return row;
}

async function loadBookings() {
    const current = ++bookingsRequest;
    const query = new URLSearchParams();
    if (filterRoom.value) query.set("roomId", filterRoom.value);
    if (filterDate.value) query.set("date", filterDate.value);
    const table = document.querySelector("#bookings-table");
    const empty = document.querySelector("#empty-state");
    table.setAttribute("aria-busy", "true");
    try {
        const list = await request("/api/bookings?" + query);
        if (current !== bookingsRequest) return;
        const body = document.querySelector("#bookings");
        body.replaceChildren();
        for (const booking of list) body.append(createBookingRow(booking));
        table.hidden = list.length === 0;
        empty.hidden = list.length !== 0;
        document.querySelector("#booking-count").textContent = "Записей: " + list.length;
        showMessage("#reservations-message", "", "success");
    } catch (error) {
        if (current !== bookingsRequest) return;
        table.hidden = true;
        empty.hidden = true;
        document.querySelector("#booking-count").textContent = "Нет данных";
        showMessage("#reservations-message", error.message, "error");
    } finally {
        if (current === bookingsRequest) table.setAttribute("aria-busy", "false");
    }
}

function validateBooking() {
    teacherInput.setCustomValidity(teacherInput.value.trim() ? "" : "Укажите ФИО преподавателя.");
    endInput.setCustomValidity(startInput.value && endInput.value && startInput.value >= endInput.value
        ? "Начало должно быть раньше окончания." : "");
    return bookingForm.reportValidity();
}

async function submitBooking(event) {
    event.preventDefault();
    if (!validateBooking()) return;
    const data = new FormData(bookingForm);
    const booking = {
        roomId: Number(data.get("roomId")),
        teacherName: data.get("teacherName").trim(),
        date: data.get("date"),
        startTime: data.get("startTime"),
        endTime: data.get("endTime")
    };
    bookingButton.disabled = true;
    bookingButton.textContent = "Сохраняем…";
    showMessage("#booking-message", "", "success");
    try {
        await request("/api/bookings", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(booking)
        });
        showMessage("#booking-message", "Аудитория " + roomNumber(booking.roomId) + " забронирована на "
            + formatDate(booking.date) + ", " + booking.startTime + "–" + booking.endTime + ".", "success");
        filterRoom.value = String(booking.roomId);
        filterDate.value = booking.date;
        await loadBookings();
    } catch (error) {
        showMessage("#booking-message", error.message, "error");
    } finally {
        bookingButton.disabled = false;
        bookingButton.textContent = "Забронировать";
    }
}

function confirmCancellation(booking) {
    cancelDialogDetails.textContent = "Аудитория " + roomNumber(booking.roomId) + " · "
        + formatDate(booking.date) + ", " + booking.startTime + "–" + booking.endTime
        + ". Преподаватель: " + booking.teacherName + ".";
    cancelDialog.returnValue = "keep";
    return new Promise(resolve => {
        cancelDialog.addEventListener("close", () => {
            resolve(cancelDialog.returnValue === "cancel-booking");
        }, { once: true });
        cancelDialog.showModal();
    });
}

async function cancelBooking(booking, button) {
    if (!await confirmCancellation(booking)) return;
    button.disabled = true;
    try {
        await request("/api/bookings/" + booking.id, { method: "DELETE" });
        await loadBookings();
        showMessage("#reservations-message", "Бронь отменена. Время снова доступно.", "success");
    } catch (error) {
        showMessage("#reservations-message", error.message, "error");
    } finally {
        button.disabled = false;
    }
}

async function initialize() {
    const now = new Date();
    const today = now.getFullYear() + "-" + String(now.getMonth() + 1).padStart(2, "0")
        + "-" + String(now.getDate()).padStart(2, "0");
    document.querySelector("#today").textContent = now.toLocaleDateString("ru-RU", { day: "numeric", month: "long", weekday: "long" });
    document.querySelector("#booking-date").value = today;
    filterDate.value = today;
    try {
        rooms = await request("/api/rooms");
        fillRoomSelects();
        renderRooms(rooms);
    } catch (error) {
        document.querySelector("#room-count").textContent = "Нет данных";
        showMessage("#rooms-message", error.message + " Обновите страницу, чтобы повторить.", "error");
    } finally {
        roomsContainer.setAttribute("aria-busy", "false");
    }
    await loadBookings();
}

document.querySelector("#capacity-form").addEventListener("submit", event => {
    event.preventDefault();
    loadRooms();
});
document.querySelector("#capacity-reset").addEventListener("click", () => {
    document.querySelector("#capacity").value = "";
    loadRooms();
});
roomSelect.addEventListener("change", () => selectRoom(roomSelect.value));
bookingForm.addEventListener("submit", submitBooking);
teacherInput.addEventListener("input", () => teacherInput.setCustomValidity(""));
startInput.addEventListener("input", () => endInput.setCustomValidity(""));
endInput.addEventListener("input", () => endInput.setCustomValidity(""));
document.querySelector("#reservations-filter").addEventListener("submit", event => {
    event.preventDefault();
    loadBookings();
});
document.querySelector("#all-dates").addEventListener("click", () => {
    filterDate.value = "";
    loadBookings();
});
initialize();
