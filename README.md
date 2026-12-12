<div align="center">

# 👑 STUMBEL GUYSI

### THE ULTIMATE 3D OBSTACLE COURSE

**Survive the obstacles. Reach the finish. Claim the crown.**

<p>
  <img src="Images/cover.png" alt="Stumbel Guysi Game Cover" width="100%">
</p>

<p>
  <img src="https://img.shields.io/badge/Unity-2022.3.62f3-black?style=for-the-badge&logo=unity" alt="Unity">
  <img src="https://img.shields.io/badge/C%23-Programming-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C Sharp">
  <img src="https://img.shields.io/badge/Platform-PC-2563EB?style=for-the-badge&logo=windows" alt="Platform">
  <img src="https://img.shields.io/badge/Genre-Obstacle%20Course-orange?style=for-the-badge" alt="Genre">
</p>

<p>
  <b>Computer Graphics — Practical Examination</b><br>
  Informatics • Universitas Gunadarma
</p>

</div>

---

## 🎮 ABOUT THE GAME

**Stumbel Guysi 👑** adalah game 3D bergenre *obstacle course* yang dikembangkan menggunakan **Unity 2022.3.62f3** untuk memenuhi ujian praktikum mata kuliah Grafik Komputer.

Terinspirasi dari *Stumble Guys* dan *Fall Guys*, game ini mengajak pemain untuk melewati arena penuh rintangan dinamis, menghindari objek berputar, dan mencapai garis akhir untuk mendapatkan mahkota sebagai simbol kemenangan.

Setiap rintangan memiliki tantangan tersendiri. Pemain harus mengatur pergerakan, menentukan waktu lompatan, dan menjaga karakter agar tidak terjatuh dari arena.

> **YOUR MISSION**
>
> Survive every obstacle, overcome the challenge, and claim the crown!

### 🗺️ Game Maps

| Map | Scene | Tantangan |
|:---:|:---|:---|
| 1 | `GamePlay` | Baling-baling dan halangan berputar. |
| 2 | `GamePlay2` | Rintangan geser, trampolin, puteran yang membawa karakter, dan rintangan yang mengelilinginya. |
| 3 | `GamePlay 3` | Baling-baling dengan arah dan kecepatan berbeda, rintangan geser, dan blok pemantul. |

Ambil mahkota di akhir setiap map untuk lanjut: **Map 1 → Map 2 → Map 3 → Main Menu**.

---

## ✨ GAME FEATURES

| Feature | Description |
|:---|:---|
| 🕹️ **Character Movement** | Kontrol karakter menggunakan WASD dengan arah gerakan mengikuti kamera. |
| 🦘 **Responsive Jump** | Sistem lompatan menggunakan Jump Buffer dan Coyote Time. |
| ⚙️ **Dynamic Obstacles** | Rintangan berputar dan bergeser yang memberikan efek knockback ketika terkena karakter. |
| 🌀 **Spinning Platform** | Puteran membawa karakter searah putarannya, sehingga pemain harus berjalan melawan arus. |
| 🤸 **Trampoline** | Memantulkan karakter ke atas ketika diinjak. |
| 🔄 **Automatic Respawn** | Karakter otomatis kembali ke titik awal ketika jatuh dari arena. |
| 🎥 **Orbit Camera** | Kamera mengikuti karakter dan dapat diputar menggunakan mouse. |
| 🏃 **Character Animation** | Animasi Idle, Run, dan Jump menggunakan Unity Animator. |
| 🗺️ **Multiple Scenes** | Main Menu dan tiga map gameplay yang dikelola menggunakan SceneManager. |
| 👑 **Victory System** | Mengambil mahkota membawa pemain ke map berikutnya, lalu kembali ke Main Menu setelah Map 3. |

---

## 🎯 GAME CONTROLS

| Input | Action |
|:---:|:---|
| `W` | Bergerak maju |
| `A` | Bergerak ke kiri |
| `S` | Bergerak mundur |
| `D` | Bergerak ke kanan |
| `SPACE` | Melompat |
| `MOUSE` | Memutar kamera |

---

## 🛠️ TECHNOLOGY STACK

<div align="center">

| Technology | Purpose |
|:---|:---|
| **Unity 2022.3.62f3** | Game Engine |
| **C#** | Gameplay Programming |
| **Rigidbody** | Physics & Character Movement |
| **Collider** | Collision Detection |
| **Animator** | Character Animation |
| **SceneManager** | Scene Management |
| **Blender** | 3D Modeling Arena & Obstacles |
| **Mixamo** | Character Animation Assets |
| **Git & Git LFS** | Version Control & Large File Management |

</div>

---

## 📂 PROJECT STRUCTURE

```text
GK_PRATIKUM/
│
├── Assets/
│   │
│   ├── Arena/
│   │   └── Arena model, Blender assets, and crown
│   │
│   ├── Material/
│   │   └── Materials and skybox
│   │
│   ├── Model/
│   │   └── Character, animations, and Animator Controller
│   │
│   ├── Prefabs/
│   │   └── Obstacle and gameplay prefabs
│   │
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   ├── GamePlay.unity
│   │   ├── GamePlay2.unity
│   │   └── GamePlay 3.unity
│   │
│   ├── Script/
│   │   └── Gameplay scripts
│   │
│   └── Ui/
│       └── User interface assets
│
├── Images/
│   └── cover.png
│
├── Packages/
├── ProjectSettings/
│
└── README.md
```

---

## 💻 MAIN SCRIPTS

Berikut merupakan script utama yang digunakan untuk mengatur mekanisme permainan:

| Script | Description |
|:---|:---|
| `CharacterMovement.cs` | Mengatur pergerakan karakter, lompatan, knockback, deteksi lantai, dan respawn. |
| `CameraMovement.cs` | Mengatur kamera orbit yang mengikuti karakter dan dapat dikontrol dengan mouse. |
| `RotasiHalangan.cs` | Mengatur rotasi rintangan menggunakan Rigidbody Kinematic. |
| `RotasiBaling.cs` | Mengatur rotasi objek baling-baling menggunakan Rigidbody Kinematic. |
| `MainMenu.cs` | Mengatur tombol Start Game dan Quit Game. |
| `PiringanPutar.cs` | Memutar setiap cincin puteran dan menghitung arus yang membawa karakter. |
| `RintanganPutar.cs` | Menggerakkan rintangan mengelilingi puteran di Map 2. |
| `RintanganGeser.cs` | Menggeser rintangan kiri kanan di Map 2. |
| `RintanganMap3.cs` | Mengatur baling-baling, rintangan geser, dan blok pemantul di Map 3. |
| `Trampolin.cs` | Memasang bidang pantul pada semua objek trampolin. |
| `BidangPantul.cs` | Memantulkan karakter ke atas saat menginjak trampolin. |

---

## 🎬 ANIMATION SYSTEM

Game ini menggunakan **Unity Animator Controller** untuk mengatur transisi animasi karakter berdasarkan kondisi gameplay.

| Animation | Description |
|:---|:---|
| **Idle** | Animasi ketika karakter tidak bergerak. |
| **Slow Run** | Animasi ketika karakter sedang berlari. |
| **Jump** | Animasi ketika karakter melompat. |

Animation assets diperoleh dari **Mixamo** dan diintegrasikan ke dalam Unity Animator Controller.

---

## 🚀 INSTALLATION & SETUP

### Requirements

- Unity Hub
- Unity Editor `2022.3.62f3`
- Git
- Git LFS
- Blender *(opsional, untuk mengedit model `.blend`)*

### 1. Install Git LFS

Download dan install Git LFS:

https://git-lfs.com/

Setelah instalasi, jalankan:

```bash
git lfs install
```

Git LFS digunakan untuk mengelola file berukuran besar, seperti model 3D dan aset project.

### 2. Clone Repository

Tersedia dua repository untuk mendapatkan source code **Stumbel Guysi 👑**.

**Main Repository**

```bash
git clone https://github.com/KemalRY76/GK_PRATIKUM.git
```

**Backup Repository**

```bash
git clone https://github.com/iPanX10/Ujian-GK-Back-Up.git
```

### 3. Open Project in Unity

1. Buka Unity Hub.
2. Pilih **Add → Add project from disk**.
3. Pilih folder hasil clone repository.
4. Buka project menggunakan Unity `2022.3.62f3`.
5. Tunggu hingga Unity menyelesaikan proses import assets.

### 4. Run The Game

1. Buka folder `Assets/Scenes/`.
2. Pilih scene `MainMenu.unity`.
3. Tekan tombol **Play** di Unity Editor.
4. Klik **Start Game** untuk memulai permainan.

---

## ⚙️ INSPECTOR CONFIGURATION

Beberapa parameter gameplay dapat disesuaikan melalui komponen **Character Movement** pada karakter (`Idle`).

| Parameter | Description |
|:---|:---|
| `Start Point` | Referensi objek StartPoint sebagai lokasi respawn. |
| `Fall Limit Y` | Batas ketinggian karakter sebelum melakukan respawn. |
| `Jump Force` | Kekuatan lompatan karakter. |
| `Move Speed` | Kecepatan pergerakan karakter. |
| `Knockback Force` | Kekuatan dorongan ketika terkena rintangan. |
| `Coyote Time` | Waktu toleransi untuk melakukan lompatan setelah meninggalkan lantai. |
| `Jump Buffer Time` | Waktu input lompat disimpan sebelum karakter menyentuh lantai. |
| `Fall Multiplier` | Pengaturan percepatan karakter saat jatuh. |

### Required Tags

Pastikan tag berikut tersedia dan digunakan sesuai kebutuhan pada objek di Unity:

- `Ground`
- `Rintangan`
- `Crown`

---

## ⚠️ TROUBLESHOOTING

### Blender could not convert the .blend file to FBX file

Jika Unity menampilkan error tersebut, export model arena dari Blender ke format FBX, kemudian letakkan file hasil export di:

```text
Assets/Arena/
```

Dengan demikian, Unity tidak perlu menjalankan Blender secara langsung untuk mengimpor model tersebut.

### Git LFS Files Are Not Downloaded

Pastikan Git LFS sudah terinstall sebelum melakukan clone.

Jalankan perintah berikut:

```bash
git lfs install
git lfs pull
```

---

## 👨‍💻 DEVELOPMENT TEAM

<div align="center">

### KemalRY76 & iPanX10

**Informatics — Universitas Gunadarma**

`3IA13`

Computer Graphics Practical Examination

</div>

---

<div align="center">

# 👑 STUMBEL GUYSI

### BUILT WITH UNITY • POWERED BY C# • DESIGNED TO CHALLENGE

*Survive the obstacles. Reach the finish. Claim the crown.*

<p>
  <b>⭐ Thank you for visiting this repository!</b>
</p>

</div>
