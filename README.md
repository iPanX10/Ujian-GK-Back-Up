<div align="center">

<img src="Images/header.svg" alt="Stumbel Guysi - 3D Obstacle Course" width="100%">

<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=22&duration=3000&pause=800&color=F59E0B&center=true&vCenter=true&width=600&lines=Survive+the+obstacles.;Reach+the+finish.;Claim+the+crown!;3+Maps+%7C+2+Characters+%7C+1+Crown" alt="Survive the obstacles. Reach the finish. Claim the crown.">

<img src="Images/cover.png" alt="Stumbel Guysi Game Cover" width="100%">

<img src="https://img.shields.io/badge/Unity-2022.3.62f3-black?style=for-the-badge&logo=unity" alt="Unity">
<img src="https://img.shields.io/badge/C%23-Programming-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C Sharp">
<img src="https://img.shields.io/badge/Platform-PC-2563EB?style=for-the-badge&logo=windows" alt="PC">
<img src="https://img.shields.io/badge/Genre-Obstacle%20Course-orange?style=for-the-badge" alt="Obstacle Course">

**Computer Graphics — Practical Examination**  
Informatics · Universitas Gunadarma · 3IA13

</div>

---

## 📖 Table of Contents

- [About the Game](#-about-the-game)
- [Game Features](#-game-features)
- [Characters & Game Modes](#-characters--game-modes)
- [Game Maps](#-game-maps)
- [Game Controls](#-game-controls)
- [Technology Stack](#-technology-stack)
- [Project Structure](#-project-structure)
- [Main Scripts](#-main-scripts)
- [Installation & Setup](#-installation--setup)
- [Inspector Configuration](#-inspector-configuration)
- [Troubleshooting](#-troubleshooting)
- [Development Team](#-development-team)

---

<div align="center">

[🎮 About](#-about-the-game) · [✨ Features](#-game-features) · [🗺️ Maps](#-game-maps) · [🎯 Controls](#-game-controls) · [🚀 Setup](#-installation--setup) · [👨‍💻 Team](#-development-team)

</div>

---

## 🔁 Game Flow

```mermaid
flowchart LR
    A([Main Menu]) --> B[Pilih Karakter]
    B --> A
    A -->|Play| C[Map 1 · Easy]
    A -->|Levels| L[Level Menu]
    L --> C & D & E
    C -->|👑 Skor| D[Map 2 · Normal]
    D -->|👑 Skor| E[Map 3 · Nightmare]
    E -->|👑 Skor| A
```

## 🎮 About the Game

**Stumbel Guysi** adalah game 3D bergenre *obstacle course* yang dikembangkan menggunakan **Unity 2022.3.62f3** sebagai project ujian praktikum mata kuliah Grafik Komputer.

Terinspirasi dari game obstacle course seperti *Stumble Guys* dan *Fall Guys*, pemain ditantang melewati arena dengan rintangan dinamis, mengatur momentum lompatan, menghindari objek bergerak, dan mencapai garis akhir untuk mendapatkan mahkota.

Game ini menyediakan dua karakter yang dapat dipilih, tiga tingkat kesulitan, sistem skor berbasis waktu, serta mekanisme permainan yang berbeda pada setiap map.

> **YOUR MISSION**  
> Survive every obstacle, overcome every challenge, and claim the crown!

---

## ✨ Game Features

| Feature | Description |
|:---|:---|
| 🧍 **Character Selection** | Pilih salah satu dari dua karakter dengan preview karakter 3D. |
| 🎚️ **Difficulty Selection** | Pilih tingkat kesulitan Easy, Normal, atau Nightmare. |
| 🕹️ **Character Movement** | Pergerakan menggunakan WASD dengan arah gerak mengikuti orientasi kamera. |
| 🦘 **Responsive Jump** | Sistem lompatan dilengkapi Jump Buffer, Coyote Time, dan pengaturan gravitasi saat jatuh. |
| ⚙️ **Dynamic Obstacles** | Rintangan berputar dan bergeser yang dapat memberikan efek knockback. |
| 🌀 **Moving Platforms** | Platform berputar yang dapat memengaruhi pergerakan karakter. |
| 🤸 **Bounce Mechanics** | Trampolin dan blok pemantul yang melontarkan karakter ke udara. |
| 🔄 **Automatic Respawn** | Karakter kembali ke titik awal ketika terjatuh dari arena. |
| 🎥 **Orbit Camera** | Kamera mengikuti karakter dan dapat diputar menggunakan mouse. |
| ⏸️ **Pause Menu** | Resume, restart map, pengaturan suara, dan kembali ke Main Menu. |
| 🔊 **Audio System** | Musik menu dan gameplay serta sound effect interaksi, lompatan, pantulan, dan kemenangan. |
| ⏱️ **Time & Score System** | Catat waktu bermain, rekor terbaik, rekor baru, dan jumlah jatuh. |
| 🏆 **Result Screen** | Menampilkan hasil permainan dan pilihan untuk mengulang, melanjutkan, atau kembali ke menu level. |

---

## 🧍 Characters & Game Modes

### Character Selection

Pemain dapat memilih salah satu dari dua karakter melalui menu pemilihan karakter. Preview karakter ditampilkan sebagai model 3D menggunakan kamera dan Render Texture. Pilihan karakter disimpan menggunakan **PlayerPrefs** agar sistem dapat memuat scene yang sesuai.

### Difficulty Levels

| Difficulty | Map | Description |
|:---:|:---:|:---|
| 🟢 **Easy** | Map 1 | Tantangan awal untuk mengenali kontrol dan mekanisme rintangan. |
| 🟡 **Normal** | Map 2 | Tantangan lanjutan dengan platform berputar dan rintangan bergerak. |
| 🔴 **Nightmare** | Map 3 | Tantangan paling sulit dengan kombinasi rintangan yang lebih kompleks. |

---

## 🗺️ Game Maps

Terdapat tiga map utama untuk masing-masing karakter.

| Map | Difficulty | Main Challenge |
|:---:|:---:|:---|
| 1 | Easy | Baling-baling dan berbagai halangan berputar. |
| 2 | Normal | Rintangan geser, trampolin, platform berputar, dan rintangan yang mengelilingi platform. |
| 3 | Nightmare | Baling-baling dengan arah dan kecepatan berbeda, rintangan geser, serta blok pemantul. |

**Objective:** Lewati seluruh rintangan dan capai mahkota di akhir arena untuk menyelesaikan map.

---

## 🎯 Game Controls

| Input | Action |
|:---:|:---|
| `W` | Bergerak maju |
| `A` | Bergerak ke kiri |
| `S` | Bergerak mundur |
| `D` | Bergerak ke kanan |
| `SPACE` | Melompat |
| `MOUSE` | Mengatur arah pandang kamera |
| `ESC` | Membuka atau menutup Pause Menu |

---

## 🛠️ Technology Stack

| Technology | Purpose |
|:---|:---|
| **Unity 2022.3.62f3** | Game Engine |
| **C#** | Gameplay Programming |
| **Rigidbody** | Physics simulation and character movement |
| **Collider** | Collision detection |
| **Animator** | Character animation |
| **SceneManager** | Scene management |
| **PlayerPrefs** | Menyimpan pilihan karakter, pengaturan suara, dan data skor |
| **Render Texture** | Menampilkan preview karakter 3D |
| **Blender** | 3D modeling dan pengolahan aset |
| **Mixamo** | Character animation assets |
| **Git & Git LFS** | Version control dan pengelolaan file berukuran besar |

---

## 📂 Project Structure

<details>
<summary><b>👉 Klik untuk melihat struktur folder</b></summary>
<br>

```text
Ujian-GK-Back-Up/
│
├── Assets/
│   ├── Arena/                 # Arena dan environment assets
│   ├── Model/                 # Model karakter dan aset animasi
│   ├── Prefabs/               # Character, obstacle, dan gameplay prefabs
│   ├── Scenes Char1/          # Scene gameplay karakter pertama
│   ├── Scene Char 2/           # Scene gameplay karakter kedua
│   ├── Scene MenuMenu/         # Main menu, level menu, dan result scenes
│   ├── Script/                # Script sistem dan mekanisme permainan
│   └── Ui/                    # Aset antarmuka pengguna
│
├── Images/
│   └── cover.png
├── Packages/
├── ProjectSettings/
├── .gitattributes
├── .gitignore
└── README.md
```

</details>

---

## 🧩 Main Scripts

<details>
<summary><b>👉 Klik untuk melihat daftar script</b></summary>
<br>

| Script | Responsibility |
|:---|:---|
| `MainMenu.cs` | Mengatur menu utama, pemilihan karakter, dan navigasi awal. |
| `PilihKarakter.cs` | Menyimpan karakter terpilih dan menentukan scene berdasarkan karakter serta map. |
| `LevelMenu.cs` | Mengatur pemilihan tingkat kesulitan Easy, Normal, dan Nightmare. |
| `PreviewKarakter.cs` | Menampilkan preview model karakter 3D menggunakan Render Texture. |
| `CharacterMovementChar2.cs` | Mengatur pergerakan, lompatan, deteksi lantai, respawn, dan jumlah jatuh karakter. |
| `CameraMovement.cs` | Mengatur kamera yang mengikuti karakter dan dapat diputar dengan mouse. |
| `PauseMenu.cs` | Mengelola pause, resume, restart, pengaturan suara, dan navigasi ke Main Menu. |
| `AudioManager.cs` | Mengelola musik dan sound effect selama permainan. |
| `TimeScore.cs` | Menghitung waktu bermain, menyimpan rekor terbaik, dan mencatat jumlah jatuh. |
| `ScoreDisplay.cs` | Menampilkan informasi skor dan hasil permainan pada UI. |
| `ScoreMenu.cs` | Mengatur navigasi dan aksi pada halaman hasil permainan. |
| `RotasiHalangan.cs` | Mengatur rotasi objek rintangan. |
| `RotasiBaling.cs` | Mengatur rotasi objek baling-baling. |
| `PiringanPutar.cs` | Mengatur platform atau piringan berputar. |
| `RintanganPutar.cs` | Mengatur rintangan yang bergerak mengelilingi platform. |
| `RintanganGeser.cs` | Mengatur rintangan yang bergerak secara horizontal. |
| `RintanganMap3.cs` | Mengatur variasi rintangan pada map ketiga. |
| `Trampolin.cs` | Mengatur komponen trampolin. |
| `BidangPantul.cs` | Memberikan gaya pantulan ketika karakter menyentuh bidang pemantul. |

</details>

---

## 🎬 Animation System

Animasi karakter dikelola menggunakan **Unity Animator Controller**.

| Animation | Description |
|:---|:---|
| **Idle** | Kondisi karakter ketika tidak bergerak. |
| **Slow Run** | Kondisi karakter ketika bergerak atau berlari. |
| **Jump** | Kondisi karakter ketika melompat. |

Animation assets diintegrasikan ke dalam Unity untuk mendukung transisi gerakan selama gameplay.

---

## 🚀 Installation & Setup

### Requirements

- Unity Hub
- Unity Editor **2022.3.62f3**
- Git
- Git LFS
- Blender *(opsional, jika ingin mengedit aset 3D)*

### 1. Install Git LFS

Unduh Git LFS melalui https://git-lfs.com/. Setelah instalasi, jalankan:

```bash
git lfs install
```

### 2. Clone Repository

```bash
git clone https://github.com/iPanX10/Ujian-GK-Back-Up.git
cd Ujian-GK-Back-Up
git lfs pull
```

### 3. Open Project in Unity

1. Buka **Unity Hub**.
2. Pilih **Add → Add project from disk**.
3. Pilih folder repository yang sudah di-clone.
4. Buka menggunakan Unity Editor **2022.3.62f3**.
5. Tunggu hingga Unity selesai mengimpor seluruh assets.

### 4. Run the Game

1. Buka scene `MainMenu.unity` di folder `Assets/Scene MenuMenu/`.
2. Pastikan scene tersedia di Build Settings.
3. Tekan tombol **Play** pada Unity Editor.
4. Pilih karakter, kemudian pilih tingkat kesulitan.
5. Selesaikan map dengan mencapai mahkota di akhir arena.

---

## ⚙️ Inspector Configuration

<details>
<summary><b>👉 Klik untuk melihat parameter Inspector</b></summary>
<br>

Beberapa parameter gameplay dapat disesuaikan melalui komponen pada GameObject karakter atau objek rintangan.

| Parameter | Description |
|:---|:---|
| `Start Point` | Referensi lokasi awal karakter atau titik respawn. |
| `Fall Limit Y` | Batas ketinggian sebelum karakter melakukan respawn. |
| `Jump Force` | Kekuatan lompatan karakter. |
| `Move Speed` | Kecepatan pergerakan karakter. |
| `Knockback Force` | Kekuatan dorongan ketika terkena rintangan. |
| `Coyote Time` | Toleransi waktu untuk melompat sesaat setelah meninggalkan permukaan. |
| `Jump Buffer Time` | Durasi input lompat disimpan sebelum karakter menyentuh lantai. |
| `Fall Multiplier` | Pengali gravitasi saat karakter jatuh. |

Pastikan referensi GameObject, Collider, Rigidbody, Animator, dan komponen lain yang dibutuhkan sudah terpasang dengan benar pada Inspector.

</details>

---

## 🔧 Troubleshooting

<details>
<summary><b>👉 Klik untuk melihat solusi masalah</b></summary>
<br>

### Blender could not convert the .blend file to FBX

Jika Unity mengalami kendala ketika mengimpor file Blender, export model dari Blender ke format FBX secara manual. Masukkan file FBX ke folder aset yang sesuai di dalam `Assets/`.

### Git LFS files are not downloaded

Pastikan Git LFS sudah terpasang dan aktif. Jalankan perintah berikut dari direktori repository:

```bash
git lfs install
git lfs pull
```

### Scene or asset is missing

1. Pastikan proses clone dan Git LFS selesai tanpa error.
2. Tunggu Unity menyelesaikan proses import.
3. Periksa folder `Assets/` dan daftar scene pada Build Settings.

</details>

---

## 👨‍💻 Development Team

<div align="center">

### KemalRY76 & iPanX10

**Informatics — Universitas Gunadarma**  
**Class: 3IA13**

Computer Graphics Practical Examination

</div>

---

<div align="center">

# 👑 STUMBEL GUYSI
### BUILT WITH UNITY · POWERED BY C# · DESIGNED TO CHALLENGE

*Survive the obstacles. Reach the finish. Claim the crown.*

**⭐ Thank you for visiting this repository!**

</div>

<img src="https://capsule-render.vercel.app/api?type=waving&color=0:F59E0B,50:7C3AED,100:2563EB&height=120&section=footer" alt="" width="100%">