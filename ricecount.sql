CREATE DATABASE IF NOT EXISTS ricecount CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE ricecount;

CREATE TABLE IF NOT EXISTS users (
  id INT AUTO_INCREMENT PRIMARY KEY,
  username VARCHAR(50) NOT NULL UNIQUE,
  password_hash CHAR(64) NOT NULL,
  role ENUM('Superadmin','Admin','User') NOT NULL,
  status ENUM('Active','Inactive') NOT NULL DEFAULT 'Active'
);

CREATE TABLE IF NOT EXISTS products (
  id INT AUTO_INCREMENT PRIMARY KEY,
  product_code VARCHAR(20) NOT NULL UNIQUE,
  name VARCHAR(100) NOT NULL,
  category VARCHAR(30) NOT NULL,
  price DECIMAL(10,2) NOT NULL DEFAULT 0,
  quantity INT NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS transactions (
  id INT AUTO_INCREMENT PRIMARY KEY,
  product_id INT NOT NULL,
  type ENUM('Stock-In','Stock-Out') NOT NULL,
  quantity INT NOT NULL,
  txn_date DATE NOT NULL,
  created_by VARCHAR(50),
  FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS settings (
  name VARCHAR(50) PRIMARY KEY,
  setting_value VARCHAR(100) NOT NULL
);

INSERT IGNORE INTO settings VALUES ('min_stock','20');

INSERT IGNORE INTO users (username,password_hash,role,status) VALUES
 ('superadmin', SHA2('super123',256), 'Superadmin','Active'),
 ('admin01',    SHA2('admin123',256), 'Admin','Active'),
 ('admin02',    SHA2('admin123',256), 'Admin','Active'),
 ('user01',     SHA2('user123',256),  'User','Active'),
 ('user02',     SHA2('user123',256),  'User','Inactive');

INSERT IGNORE INTO products (product_code,name,category,price,quantity) VALUES
 ('P-001','Jasmine Rice','Premium',2350,120),
 ('P-002','Dinorado Rice','Premium',2500,85),
 ('P-003','Sinandomeng','Regular',2050,200),
 ('P-004','NFA Rice','Regular',1800,310),
 ('P-005','Malagkit (Glutinous)','Specialty',2700,40),
 ('P-006','Brown Rice','Specialty',2900,18),
 ('P-007','Black Rice','Specialty',3200,25),
 ('P-008','Well-milled Rice','Regular',1950,150),
 ('P-009','Red Rice','Specialty',2800,30);
