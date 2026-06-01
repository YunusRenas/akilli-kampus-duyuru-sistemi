const fallbackAnnouncements = [
  {
    type: "exam",
    label: "Sınav",
    title: "BIL 3204 Final Sınavı Güncellendi",
    body: "Yazılım Mimari ve Tasarımı final sınavı 10 Haziran saat 10.00 olarak güncellenmiştir.",
    date: "Bugün, 09.30",
    observers: ["Ö", "ÖG", "E"],
  },
  {
    type: "event",
    label: "Etkinlik",
    title: "Kampüs Semineri: Yapay Zeka ve Yazılım",
    body: "Mühendislik Fakültesi konferans salonunda sektör temsilcileri ile teknik seminer düzenlenecektir.",
    date: "Dün, 16.10",
    observers: ["Ö", "A", "M"],
  },
  {
    type: "food",
    label: "Yemekhane",
    title: "Haftalık Yemekhane Menüsü Yayınlandı",
    body: "Öğle menüsü ve kalori bilgileri kampüs duyuru sistemi üzerinden erişime açılmıştır.",
    date: "Pazartesi, 11.45",
    observers: ["Ö", "P"],
  },
];

let announcements = [...fallbackAnnouncements];
const list = document.querySelector("#announcementList");
const sidebar = document.querySelector("#sidebar");
const collapseButton = document.querySelector("#collapseButton");
const refreshButton = document.querySelector("#refreshButton");

function renderAnnouncements() {
  list.innerHTML = announcements
    .map(
      (announcement) => `
        <article class="announcement-card">
          <div>
            <div class="card-meta">
              <span class="badge ${announcement.type}">${announcement.label}</span>
              <span class="date">${announcement.date}</span>
            </div>
            <h3>${announcement.title}</h3>
            <p>${announcement.body}</p>
          </div>
          <div class="observer-stack" aria-label="Bilgilendirilen kullanıcılar">
            ${announcement.observers.map((observer) => `<span>${observer}</span>`).join("")}
          </div>
        </article>
      `
    )
    .join("");
}

function mapAnnouncement(announcement) {
  const types = {
    Exam: { type: "exam", label: "Sınav" },
    Event: { type: "event", label: "Etkinlik" },
    FoodMenu: { type: "food", label: "Yemekhane" },
    Library: { type: "event", label: "Kütüphane" },
  };

  return {
    ...(types[announcement.duyuruTipi] ?? { type: "event", label: "Duyuru" }),
    title: announcement.baslik,
    body: announcement.icerik,
    date: new Date(announcement.yayinlanmaTarihiUtc).toLocaleString("tr-TR"),
    observers: ["Ö", "ÖG", "S"],
  };
}

async function loadAnnouncements() {
  refreshButton.textContent = "Yenileniyor...";

  try {
    const response = await fetch("/api/duyurular");

    if (!response.ok) {
      throw new Error("Duyurular alınamadı.");
    }

    const apiAnnouncements = await response.json();
    announcements = apiAnnouncements.length
      ? apiAnnouncements.map(mapAnnouncement)
      : [...fallbackAnnouncements];
  } catch {
    announcements = [...fallbackAnnouncements];
  }

  renderAnnouncements();
  refreshButton.textContent = "Duyuruları Yenile";
}

collapseButton.addEventListener("click", () => {
  sidebar.classList.toggle("collapsed");
});

refreshButton.addEventListener("click", loadAnnouncements);
loadAnnouncements();
