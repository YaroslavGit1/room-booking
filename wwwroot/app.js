const container = document.querySelector("#rooms");
const capacity = document.querySelector("#capacity");
const message = document.querySelector("#message");
let requestNumber = 0;

async function loadRooms() {
    const current = ++requestNumber;
    message.textContent = "Загрузка…";
    try {
        const query = capacity.value ? "?minCapacity=" + encodeURIComponent(capacity.value) : "";
        const response = await fetch("/api/rooms" + query);
        if (!response.ok) throw new Error("Не удалось получить аудитории: " + response.status);
        const rooms = await response.json();
        if (current !== requestNumber) return;
        container.replaceChildren();
        for (const room of rooms) {
            const card = document.createElement("article");
            card.className = "room-card";
            const title = document.createElement("h3");
            title.textContent = "Аудитория " + room.number;
            const count = document.createElement("p");
            count.textContent = "Мест: " + room.capacity;
            const equipment = document.createElement("p");
            equipment.textContent = room.equipment;
            card.append(title, count, equipment);
            container.append(card);
        }
        message.textContent = rooms.length ? "Найдено: " + rooms.length : "Подходящих аудиторий нет.";
    } catch (error) {
        if (current === requestNumber) message.textContent = "Ошибка: " + error.message;
    }
}

document.querySelector("#capacity-form").addEventListener("submit", event => {
    event.preventDefault();
    loadRooms();
});
document.querySelector("#reset").addEventListener("click", () => {
    capacity.value = "";
    loadRooms();
});
loadRooms();
