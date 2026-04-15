-- ============================================================
-- E-COMMERCE DATABASE
-- ============================================================

-- Drop tables if exists (urutan terbalik karena foreign key)
DROP TABLE IF EXISTS order_items;
DROP TABLE IF EXISTS orders;
DROP TABLE IF EXISTS products;
DROP TABLE IF EXISTS customers;

-- ============================================================
-- TABLE: customers
-- ============================================================
CREATE TABLE customers (
    id          SERIAL PRIMARY KEY,
    name        VARCHAR(100) NOT NULL,
    email       VARCHAR(100) NOT NULL UNIQUE,
    phone       VARCHAR(20),
    address     TEXT,
    created_at  TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Index pada email
CREATE INDEX idx_customers_email ON customers(email);

-- ============================================================
-- TABLE: products
-- ============================================================
CREATE TABLE products (
    id          SERIAL PRIMARY KEY,
    name        VARCHAR(150) NOT NULL,
    description TEXT,
    price       NUMERIC(12, 2) NOT NULL CHECK (price >= 0),
    stock       INTEGER NOT NULL DEFAULT 0 CHECK (stock >= 0),
    category    VARCHAR(50),
    created_at  TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Index pada category dan name
CREATE INDEX idx_products_category ON products(category);
CREATE INDEX idx_products_name     ON products(name);

-- ============================================================
-- TABLE: orders
-- ============================================================
CREATE TABLE orders (
    id              SERIAL PRIMARY KEY,
    customer_id     INTEGER NOT NULL REFERENCES customers(id) ON DELETE CASCADE,
    status          VARCHAR(20) NOT NULL DEFAULT 'pending'
                        CHECK (status IN ('pending', 'processing', 'shipped', 'delivered', 'cancelled')),
    total_price     NUMERIC(12, 2) NOT NULL DEFAULT 0,
    notes           TEXT,
    created_at      TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Index pada customer_id dan status
CREATE INDEX idx_orders_customer_id ON orders(customer_id);
CREATE INDEX idx_orders_status      ON orders(status);

-- ============================================================
-- TABLE: order_items (tabel relasi orders <-> products)
-- ============================================================
CREATE TABLE order_items (
    id          SERIAL PRIMARY KEY,
    order_id    INTEGER NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id  INTEGER NOT NULL REFERENCES products(id) ON DELETE CASCADE,
    quantity    INTEGER NOT NULL CHECK (quantity > 0),
    unit_price  NUMERIC(12, 2) NOT NULL CHECK (unit_price >= 0),
    created_at  TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Index pada order_id dan product_id
CREATE INDEX idx_order_items_order_id   ON order_items(order_id);
CREATE INDEX idx_order_items_product_id ON order_items(product_id);

-- ============================================================
-- SAMPLE DATA: customers
-- ============================================================
INSERT INTO customers (name, email, phone, address) VALUES
    ('Toni Akbar Sebastiansyah',    'toni@email.com',    '081234567890', 'Jl. Panjaitan Tanggul'),
    ('Advent Nito Reinner J',     'advent@email.com',    '082345678901', 'Jl. Pahlawan Papua'),
    ('Bayu Aji Saputra',     'bayu@email.com',    '083456789012', 'Jl. Kenanga Banyuwangi'),
    ('Muhammad Rafli Zulfikar',    'rafli@email.com',    '084567890123', 'Jl. Anggrek Lumajang'),
    ('Alwin Ghazali',   'alwin@email.com',   '085678901234', 'Jl. Dahlia Arjasa');

-- ============================================================
-- SAMPLE DATA: products
-- ============================================================
INSERT INTO products (name, description, price, stock, category) VALUES
    ('Laptop ASUS VivoBook',    'Laptop 14 inch, RAM 8GB, SSD 512GB',   8500000,  15, 'Elektronik'),
    ('Mouse Wireless Logitech', 'Mouse wireless ergonomis, daya tahan lama', 250000, 50, 'Aksesoris'),
    ('Keyboard Mechanical',     'Keyboard mekanikal RGB, switch blue',   750000,  30, 'Aksesoris'),
    ('Monitor 24 inch FHD',     'Monitor IPS 24 inch Full HD 75Hz',     2200000,  10, 'Elektronik'),
    ('Tas Laptop Ransel',       'Tas ransel laptop anti air, kapasitas 20L', 350000, 40, 'Tas'),
    ('Headphone Sony',          'Headphone over-ear, noise cancelling',  1500000,  20, 'Elektronik'),
    ('USB Hub 4 Port',          'USB 3.0 Hub 4 port dengan indikator LED', 120000, 60, 'Aksesoris');

-- ============================================================
-- SAMPLE DATA: orders
-- ============================================================
INSERT INTO orders (customer_id, status, total_price, notes) VALUES
    (1, 'delivered',   8750000, 'Dikirim pagi hari'),
    (2, 'shipped',     1000000, NULL),
    (3, 'processing',  2200000, 'Tolong dibungkus rapi'),
    (4, 'pending',      370000, NULL),
    (5, 'cancelled',   8500000, 'Pembatalan oleh pelanggan'),
    (1, 'delivered',    750000, NULL);

-- ============================================================
-- SAMPLE DATA: order_items
-- ============================================================
INSERT INTO order_items (order_id, product_id, quantity, unit_price) VALUES
    (1, 1, 1, 8500000),  
    (1, 2, 1,  250000),  
    (2, 3, 1,  750000),  
    (2, 5, 1,  250000),  
    (3, 4, 1, 2200000),  
    (4, 2, 1,  250000),  
    (4, 5, 1,  120000),  
    (5, 1, 1, 8500000),  
    (6, 3, 1,  750000);  


select * from customers;
select * from products;
select * from orders;

