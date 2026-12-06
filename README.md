
<div align="center">

# 👑 STUMBEL GUYSI

### 3D Obstacle Course Game — Built with Unity

<p>
  A fun and challenging 3D obstacle course game inspired by
  <strong>Stumble Guys</strong> and <strong>Fall Guys</strong>.
  <br>
  Dodge obstacles, survive the arena, and claim the crown!
</p>

<p>
  <img src="https://img.shields.io/badge/Unity-2022.3.62f3-black?logo=unity" alt="Unity">
  <img src="https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/Platform-PC-blue?logo=windows" alt="Platform">
  <img src="https://img.shields.io/badge/Project-Computer%20Graphics-orange" alt="Project">
</p>

</div>

---

## 🎮 About The Game

**Stumbel Guysi 👑** adalah game 3D bergenre obstacle course yang dikembangkan menggunakan Unity untuk memenuhi ujian praktikum mata kuliah Grafik Komputer.

Pemain mengendalikan karakter untuk melewati arena yang dipenuhi berbagai rintangan dinamis, seperti baling-baling dan objek berputar. Pemain harus menghindari setiap rintangan, menjaga keseimbangan, dan mencapai garis akhir untuk mengambil mahkota sebagai simbol kemenangan.

Jika karakter terkena rintangan, karakter akan terpental. Jika jatuh dari arena, karakter akan otomatis kembali ke titik awal.

**Your mission is simple: Survive the obstacles and claim the crown!**

---

## ✨ Features

| Feature | Description |
|---|---|
| 🕹️ Character Movement | Kontrol karakter menggunakan WASD dengan arah gerakan mengikuti kamera |
| 🦘 Responsive Jump | Sistem lompatan menggunakan Jump Buffer dan Coyote Time |
| ⚙️ Dynamic Obstacles | Rintangan berputar yang dapat memberikan efek knockback |
| 🔄 Automatic Respawn | Karakter kembali ke garis start ketika jatuh dari arena |
| 🎥 Orbit Camera | Kamera mengikuti karakter dan dapat diputar menggunakan mouse |
| 🏃 Character Animation | Animasi Idle, Run, dan Jump menggunakan Animator |
| 🗺️ Multiple Scenes | Main Menu dan GamePlay menggunakan SceneManager |
| 👑 Victory System | Mengambil mahkota di garis akhir akan mengembalikan pemain ke Main Menu |

---

## 🎯 Game Controls

| Input | Action |
|:---:|---|
| `W` | Bergerak maju |
| `A` | Bergerak ke kiri |
| `S` | Bergerak mundur |
| `D` | Bergerak ke kanan |
| `SPACE` | Melompat |
| `MOUSE` | Memutar kamera |

---

## 🛠️ Tech Stack

| Technology | Usage |
|---|---|
| Unity 2022.3.62f3 | Game Engine |
| C# | Gameplay Programming |
| Rigidbody | Physics & Character Movement |
| Collider | Collision Detection |
| Animator | Character Animation |
| SceneManager | Scene Management |
| Blender | 3D Modeling Arena & Obstacles |
| Mixamo | Character Animation Assets |
| Git | Version Control |
| Git LFS | Large File Management |

---

## 📂 Project Structure

```text
GK_PRATIKUM/
│
├── Assets/
│   │
│   ├── Arena/
│   │   └── Model arena dari Blender dan mahkota
│   │
│   ├── Model/
│   │   └── Karakter, animasi, dan Animator Controller
│   │
│   ├── Prefabs/
│   │   └── Prefab rintangan dan objek gameplay
│   │
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   └── GamePlay.unity
│   │
│   ├── Script/
│   │   └── Gameplay scripts
│   │
│   └── Ui/
│       └── Aset tampilan menu
│
├── Packages/
├── ProjectSettings/
│
└── README.md
```

---

## 💻 Main Scripts

Berikut adalah script utama yang digunakan dalam gameplay:

| Script | Description |
|---|---|
| `CharacterMovement.cs` | Mengatur pergerakan karakter, lompatan, knockback, deteksi lantai, dan respawn |
| `CameraMovement.cs` | Mengatur kamera orbit yang mengikuti karakter dan dapat dikontrol dengan mouse |
| `RotasiHalangan.cs` | Mengatur rotasi rintangan menggunakan Rigidbody Kinematic |
| `RotasiBaling.cs` | Mengatur rotasi objek baling-baling menggunakan Rigidbody Kinematic |
| `MainMenu.cs` | Mengatur tombol Start Game dan Quit Game |

---

## 🎬 Animation System

Game ini menggunakan Unity Animator untuk mengatur transisi animasi karakter.

| Animation | Description |
|---|---|
| Idle | Animasi ketika karakter tidak bergerak |
| Slow Run | Animasi ketika karakter berlari |
| Jump | Animasi ketika karakter melompat |

Animation assets diperoleh dari **Mixamo** dan diintegrasikan ke dalam Unity Animator Controller.

---

## 🚀 Installation & Setup

### Requirements

- Unity Hub
- Unity Editor `2022.3.62f3`
- Git
- Git LFS
- Blender (opsional, untuk mengedit model `.blend`)

### 1. Install Git LFS

Download dan install Git LFS melalui:

https://git-lfs.com/

Setelah instalasi, jalankan perintah:

```bash
git lfs install
```

**Important:** Git LFS diperlukan untuk mengunduh model 3D dan gambar yang disimpan sebagai file besar.

### 2. Clone Repository

Tersedia dua repository untuk mendapatkan source code **Stumbel Guysi 👑**.

**Main Repository — GK_PRATIKUM**

[https://github.com/KemalRY76/GK_PRATIKUM](https://github.com/KemalRY76/GK_PRATIKUM)

```bash
git clone https://github.com/KemalRY76/GK_PRATIKUM.git
```

**Backup Repository — Ujian-GK-Back-Up**

[https://github.com/iPanX10/Ujian-GK-Back-Up](https://github.com/iPanX10/Ujian-GK-Back-Up)

```bash
git clone https://github.com/iPanX10/Ujian-GK-Back-Up.git
```

### 3. Open Project in Unity

1. Buka Unity Hub.
2. Pilih **Add → Add project from disk**.
3. Pilih folder hasil clone repository.
4. Buka menggunakan Unity `2022.3.62f3`.
5. Tunggu Unity menyelesaikan proses import assets.

### 4. Run The Game

1. Buka folder `Assets/Scenes/`.
2. Pilih scene `MainMenu.unity`.
3. Tekan tombol **Play** di Unity Editor.
4. Klik Start Game untuk memulai permainan.

---

## ⚙️ Inspector Configuration

Beberapa parameter dapat disesuaikan melalui komponen **Character Movement** pada karakter (`Idle`).

| Parameter | Description |
|---|---|
| `Start Point` | Referensi objek StartPoint sebagai lokasi respawn |
| `Fall Limit Y` | Batas ketinggian karakter sebelum melakukan respawn |
| `Jump Force` | Kekuatan lompatan karakter |
| `Move Speed` | Kecepatan pergerakan karakter |
| `Knockback Force` | Kekuatan dorongan ketika terkena rintangan |
| `Coyote Time` | Waktu toleransi untuk melakukan lompatan setelah meninggalkan lantai |
| `Jump Buffer Time` | Waktu input lompat disimpan sebelum karakter menyentuh lantai |
| `Fall Multiplier` | Pengaturan percepatan karakter saat jatuh |

### Required Tags

Pastikan tag berikut tersedia dan digunakan sesuai kebutuhan pada objek di Unity:

- `Ground`
- `Rintangan`
- `Crown`

---

## ⚠️ Troubleshooting

### Blender could not convert the .blend file to FBX file

Jika Unity menampilkan error tersebut, export model arena dari Blender ke format FBX, kemudian letakkan file hasil export di folder:

```text
Assets/Arena/
```

Dengan demikian, Unity tidak perlu menjalankan Blender untuk mengimpor model tersebut.

### Git LFS Files Are Not Downloaded

Pastikan Git LFS sudah terinstall sebelum melakukan clone.

Jalankan:

```bash
git lfs install
git lfs pull
```

---

## 👨‍💻 Developer

<div align="center">

### Audhril Dwi Van Dharma Pranata

**Informatika — Universitas Gunadarma**

Class: `3IA13`

Computer Graphics Practical Examination

</div>

---

<div align="center">

# 👑 STUMBEL GUYSI

**Built with Unity • Powered by C# • Designed to Challenge**

*Survive the obstacles. Reach the finish. Claim the crown!*

⭐ Thank you for visiting this repository!

</div>
