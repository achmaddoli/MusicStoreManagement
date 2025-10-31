-- phpMyAdmin SQL Dump
-- version 5.2.0
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Waktu pembuatan: 31 Jul 2023 pada 08.59
-- Versi server: 10.4.24-MariaDB
-- Versi PHP: 7.4.29

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `db_musik`
--

-- --------------------------------------------------------

--
-- Struktur dari tabel `tbbarang`
--

CREATE TABLE `tbbarang` (
  `id_barang` varchar(5) NOT NULL,
  `nama_barang` varchar(50) NOT NULL,
  `stok_barang` int(4) NOT NULL,
  `harga_barang` int(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data untuk tabel `tbbarang`
--

INSERT INTO `tbbarang` (`id_barang`, `nama_barang`, `stok_barang`, `harga_barang`) VALUES
('01', 'SENAR GITAR', 9, 25000),
('02', 'SENAR GITAR NYLON', 10, 25000),
('03', 'GITAR AKUSTIK', 10, 800000),
('04', 'GITAR AKUSTIK ELEKTRIK', 10, 1200000),
('05', 'GITAR  ELEKTRIK', 10, 2000000),
('06', 'PICK', 10, 2500);

-- --------------------------------------------------------

--
-- Struktur dari tabel `tbpelanggan`
--

CREATE TABLE `tbpelanggan` (
  `id_pelanggan` varchar(5) NOT NULL,
  `nama_pelanggan` varchar(30) NOT NULL,
  `alamat` varchar(100) NOT NULL,
  `nomor_telepon` varchar(25) NOT NULL,
  `email` varchar(100) NOT NULL,
  `Komentar_pelanggan` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data untuk tabel `tbpelanggan`
--

INSERT INTO `tbpelanggan` (`id_pelanggan`, `nama_pelanggan`, `alamat`, `nomor_telepon`, `email`, `Komentar_pelanggan`) VALUES
('0001', 'M REZA FAHLEVI', 'JL LUNJUK', '089527224995', 'reza31muhammad@gmail.com', ''),
('0002', 'SAKRA ', 'PALEMBANG', '089765433241', 'sakra@gmail.com', ''),
('0003', 'alek', 'jogja', '089708970897', 'lek@gmail.com', 'hai'),
('0004', 'NOFRI', 'PDG', '089765677876', 'RAESA@GMAIL.COM', ''),
('0005', 'ferguso', 'mexico', '098776544321', 'guso@gmail.com', 'the best toko in plg');

-- --------------------------------------------------------

--
-- Struktur dari tabel `tbtransaksi`
--

CREATE TABLE `tbtransaksi` (
  `kode_transaksi` varchar(5) NOT NULL,
  `tanggal` date NOT NULL,
  `id_pelanggan` varchar(5) NOT NULL,
  `id_barang` varchar(5) NOT NULL,
  `nama_Pelanggan` varchar(40) NOT NULL,
  `nama_barang` varchar(50) NOT NULL,
  `jumlah` int(5) NOT NULL,
  `harga_barang` int(15) NOT NULL,
  `total` varchar(10) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data untuk tabel `tbtransaksi`
--

INSERT INTO `tbtransaksi` (`kode_transaksi`, `tanggal`, `id_pelanggan`, `id_barang`, `nama_Pelanggan`, `nama_barang`, `jumlah`, `harga_barang`, `total`) VALUES
('1', '2023-07-22', '0001', '01', 'M REZA FAHLEVI', 'SENAR GITAR', 25000, 6, '150000');

-- --------------------------------------------------------

--
-- Struktur dari tabel `user`
--

CREATE TABLE `user` (
  `id_user` varchar(5) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data untuk tabel `user`
--

INSERT INTO `user` (`id_user`, `username`, `password`) VALUES
('1', 'admin', 'admin');

--
-- Indexes for dumped tables
--

--
-- Indeks untuk tabel `tbbarang`
--
ALTER TABLE `tbbarang`
  ADD PRIMARY KEY (`id_barang`);

--
-- Indeks untuk tabel `tbpelanggan`
--
ALTER TABLE `tbpelanggan`
  ADD PRIMARY KEY (`id_pelanggan`);

--
-- Indeks untuk tabel `tbtransaksi`
--
ALTER TABLE `tbtransaksi`
  ADD PRIMARY KEY (`kode_transaksi`),
  ADD KEY `id_pelanggan` (`id_pelanggan`);

--
-- Indeks untuk tabel `user`
--
ALTER TABLE `user`
  ADD PRIMARY KEY (`id_user`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
