-- ============================================================
-- TABLE 2: Customers (Admin + Customer Panel)
-- Registered customers who order furniture
-- ============================================================
CREATE TABLE IF NOT EXISTS Customers (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Phone VARCHAR(15) NOT NULL,
    Password VARCHAR(255) NOT NULL,
    Address VARCHAR(500) NULL,
    City VARCHAR(100) NULL,
    PostalCode VARCHAR(10) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 3: Categories (Admin + Customer Panel)
-- Furniture categories (Sofas, Chairs, Tables, Beds, etc.)
-- ============================================================
CREATE TABLE IF NOT EXISTS Categories (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description VARCHAR(500) NULL,
    ImageUrl VARCHAR(255) NULL,
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 4: Furnitures (Admin + Customer Panel)
-- Furniture items available for ordering
-- ============================================================
CREATE TABLE IF NOT EXISTS Furnitures (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(200) NOT NULL,
    Description VARCHAR(1000) NULL,
    Price DECIMAL(18,2) NOT NULL,
    ImageUrl VARCHAR(255) NULL,
    Color VARCHAR(50) NULL,
    Material VARCHAR(50) NULL,
    Dimensions VARCHAR(100) NULL,
    Stock INT NOT NULL DEFAULT 0,
    IsAvailable TINYINT(1) NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CategoryId INT NOT NULL,
    CONSTRAINT FK_Furnitures_Categories FOREIGN KEY (CategoryId) 
        REFERENCES Categories(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 5: Orders (Admin + Customer Panel)
-- Customer orders for furniture items
-- ============================================================
CREATE TABLE IF NOT EXISTS Orders (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    OrderNumber VARCHAR(50) NOT NULL UNIQUE,
    OrderDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TotalAmount DECIMAL(18,2) NOT NULL,
    DiscountAmount DECIMAL(18,2) NULL DEFAULT 0,
    Status VARCHAR(50) NOT NULL DEFAULT 'Pending',       -- Pending, Confirmed, Shipped, Delivered, Cancelled
    DeliveryAddress VARCHAR(500) NULL,
    DeliveryCity VARCHAR(100) NULL,
    DeliveryPostalCode VARCHAR(10) NULL,
    ContactPhone VARCHAR(15) NULL,
    DeliveryDate DATETIME NULL,
    Notes VARCHAR(1000) NULL,
    CouponCode VARCHAR(50) NULL,
    CustomerId INT NOT NULL,
    CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerId) 
        REFERENCES Customers(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 6: OrderItems (Admin + Customer Panel)
-- Individual items within an order
-- ============================================================
CREATE TABLE IF NOT EXISTS OrderItems (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    OrderId INT NOT NULL,
    FurnitureId INT NOT NULL,
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) 
        REFERENCES Orders(Id) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Furnitures FOREIGN KEY (FurnitureId) 
        REFERENCES Furnitures(Id) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 7: CartItems (Customer Panel)
-- Shopping cart items for customers
-- ============================================================
CREATE TABLE IF NOT EXISTS CartItems (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
    CreatedAt DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    CustomerId INT NOT NULL,
    FurnitureId INT NOT NULL,
    CONSTRAINT FK_CartItems_Customers FOREIGN KEY (CustomerId) 
        REFERENCES Customers(Id) ON DELETE CASCADE,
    CONSTRAINT FK_CartItems_Furnitures FOREIGN KEY (FurnitureId) 
        REFERENCES Furnitures(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 8: Combos (Admin + Customer Panel)
-- Furniture combo/bundle deals
-- ============================================================
CREATE TABLE IF NOT EXISTS Combos (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(200) NOT NULL,
    Description VARCHAR(1000) NULL,
    ImageUrl VARCHAR(255) NULL,
    OriginalPrice DECIMAL(18,2) NOT NULL,
    DiscountedPrice DECIMAL(18,2) NOT NULL,
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 9: ComboItems (Admin + Customer Panel)
-- Individual furniture items within a combo
-- ============================================================
CREATE TABLE IF NOT EXISTS ComboItems (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ComboId INT NOT NULL,
    FurnitureId INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    ItemDiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_ComboItems_Combos FOREIGN KEY (ComboId) 
        REFERENCES Combos(Id) ON DELETE CASCADE,
    CONSTRAINT FK_ComboItems_Furnitures FOREIGN KEY (FurnitureId) 
        REFERENCES Furnitures(Id) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 10: Coupons (Admin + Customer Panel)
-- Discount coupons for customer orders
-- ============================================================
CREATE TABLE IF NOT EXISTS Coupons (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    CouponCode VARCHAR(20) NOT NULL UNIQUE,
    Description VARCHAR(200) NOT NULL,
    DiscountType VARCHAR(20) NOT NULL DEFAULT 'Percentage',  -- Percentage, Fixed
    DiscountValue DECIMAL(10,2) NOT NULL,
    MaxDiscountAmount DECIMAL(10,2) NULL,
    MinimumOrderAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
    StartDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ExpiryDate DATETIME NOT NULL,
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    UsageLimit INT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 11: CustomerCoupons (Admin Panel)
-- Tracks coupon assignments and usage per customer
-- ============================================================
CREATE TABLE IF NOT EXISTS CustomerCoupons (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    CustomerId INT NOT NULL,
    CouponId INT NOT NULL,
    AssignedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    RemainingUsage INT NOT NULL DEFAULT 1,
    UsedDate DATETIME NULL,
    IsUsed TINYINT(1) NOT NULL DEFAULT 0,
    OrderId INT NULL,
    CONSTRAINT FK_CustomerCoupons_Customers FOREIGN KEY (CustomerId) 
        REFERENCES Customers(Id) ON DELETE CASCADE,
    CONSTRAINT FK_CustomerCoupons_Coupons FOREIGN KEY (CouponId) 
        REFERENCES Coupons(Id) ON DELETE CASCADE,
    CONSTRAINT FK_CustomerCoupons_Orders FOREIGN KEY (OrderId) 
        REFERENCES Orders(Id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 12: Reviews (Admin + Customer Panel)
-- Customer reviews and ratings for furniture items
-- ============================================================
CREATE TABLE IF NOT EXISTS Reviews (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment VARCHAR(1000) NULL,
    Title VARCHAR(200) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsApproved TINYINT(1) NOT NULL DEFAULT 1,
    CustomerId INT NOT NULL,
    FurnitureId INT NOT NULL,
    CONSTRAINT FK_Reviews_Customers FOREIGN KEY (CustomerId) 
        REFERENCES Customers(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Reviews_Furnitures FOREIGN KEY (FurnitureId) 
        REFERENCES Furnitures(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- TABLE 13: PaymentTransactions (Admin Panel)
-- Payment transaction records for orders
-- ============================================================
CREATE TABLE IF NOT EXISTS PaymentTransactions (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TransactionId VARCHAR(50) NOT NULL UNIQUE,
    OrderId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod VARCHAR(50) NOT NULL DEFAULT 'Cash',   -- Cash, Credit Card, Debit Card, UPI, Net Banking, Wallet
    PaymentStatus VARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Completed, Failed, Refunded
    TransactionDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Remarks VARCHAR(500) NULL,
    GatewayResponse VARCHAR(100) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_PaymentTransactions_Orders FOREIGN KEY (OrderId) 
        REFERENCES Orders(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- INSERT: Customers
-- ============================================================
INSERT INTO Customers (FirstName, LastName, Email, Phone, Password, Address, City, PostalCode, CreatedAt, IsActive) VALUES
('Amit', 'Sharma', 'amit.sharma@email.com', '9898765432', 'cust123', '123, MG Road, Near Bus Stand', 'Ahmedabad', '380001', NOW(), 1),

-- ============================================================
-- INSERT: Categories
-- ============================================================
INSERT INTO Categories (Name, Description, ImageUrl, IsActive, CreatedAt) VALUES
('Sofas', 'Comfortable sofas and couches for your living room', 'https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=400', 1, NOW()),
('Chairs', 'Dining chairs, office chairs and accent chairs', 'https://images.unsplash.com/photo-1506439773649-6e0eb8cfb237?w=400', 1, NOW()),
('Tables', 'Dining tables, coffee tables and study tables', 'https://images.unsplash.com/photo-1449247709967-d4461a6a6103?w=400', 1, NOW()),
('Beds', 'Comfortable beds and mattresses for restful sleep', 'https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?w=400', 1, NOW()),
('Storage', 'Wardrobes, bookshelves and storage solutions', 'https://images.unsplash.com/photo-1558618047-3c8c76ca7d13?w=400', 1, NOW());

-- ============================================================
-- INSERT: Furnitures
-- ============================================================
INSERT INTO Furnitures (Name, Description, Price, ImageUrl, Color, Material, Dimensions, Stock, IsAvailable, CreatedAt, CategoryId) VALUES
('Modern 3-Seater Sofa', 'Comfortable modern sofa with premium fabric upholstery', 45000.00, 'https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=600', 'Gray', 'Fabric', '200x90x85 cm', 15, 1, NOW(), 1),
('Leather Recliner Sofa', 'Luxurious leather recliner sofa with adjustable headrest', 65000.00, 'https://images.unsplash.com/photo-1555041469-a586c61ea9bc?w=600', 'Brown', 'Leather', '180x95x90 cm', 8, 1, NOW(), 1),
('Ergonomic Office Chair', 'Comfortable office chair with lumbar support and mesh back', 12000.00, 'https://images.unsplash.com/photo-1506439773649-6e0eb8cfb237?w=600', 'Black', 'Mesh', '60x60x120 cm', 25, 1, NOW(), 2),
('Wooden Dining Chair', 'Classic wooden dining chair with cushioned seat', 3500.00, 'https://images.unsplash.com/photo-1549497538-303791108f95?w=600', 'Natural', 'Wood', '45x45x85 cm', 40, 1, NOW(), 2),

-- ============================================================
-- INSERT: Orders
-- ============================================================
INSERT INTO Orders (OrderNumber, OrderDate, TotalAmount, DiscountAmount, Status, DeliveryAddress, DeliveryCity, DeliveryPostalCode, ContactPhone, DeliveryDate, Notes, CouponCode, CustomerId) VALUES
('ORD-20260301-001', '2026-03-01 10:30:00', 45000.00, 0, 'Delivered', '123, MG Road, Near Bus Stand', 'Ahmedabad', '380001', '9898765432', '2026-03-05 14:00:00', 'Please handle with care', NULL, 1),
('ORD-20260305-002', '2026-03-05 14:15:00', 15500.00, 500.00, 'Delivered', '456, SG Highway, Bodakdev', 'Ahmedabad', '380054', '9898765433', '2026-03-09 11:00:00', NULL, 'WELCOME10', 2),
('ORD-20260308-003', '2026-03-08 09:45:00', 55000.00, 0, 'Shipped', '789, CG Road, Navrangpura', 'Ahmedabad', '380009', '9898765434', NULL, 'Deliver on weekend', NULL, 3),
('ORD-20260310-004', '2026-03-10 16:20:00', 65000.00, 5000.00, 'Confirmed', '101, Satellite Road', 'Ahmedabad', '380015', '9898765435', NULL, NULL, 'FLAT5000', 4),

-- ============================================================
-- INSERT: OrderItems
-- ============================================================
INSERT INTO OrderItems (Quantity, UnitPrice, TotalPrice, OrderId, FurnitureId) VALUES
(1, 45000.00, 45000.00, 1, 1),
(1, 12000.00, 12000.00, 2, 3),
(1, 3500.00, 3500.00, 2, 4),

-- ============================================================
-- INSERT: Combos
-- ============================================================
INSERT INTO Combos (Name, Description, ImageUrl, OriginalPrice, DiscountedPrice, IsActive, CreatedAt) VALUES
('Living Room Set', 'Modern sofa + glass coffee table combo for your living room', 'https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=600', 63000.00, 55000.00, 1, NOW()),
('Dining Room Set', 'Wooden dining table + 4 dining chairs for family meals', 'https://images.unsplash.com/photo-1581539250439-c96689b516dd?w=600', 49000.00, 42000.00, 1, NOW()),
('Bedroom Complete Set', 'King size bed + 3-door wardrobe for your bedroom', 'https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?w=600', 83000.00, 72000.00, 1, NOW());

-- ============================================================
-- INSERT: ComboItems
-- ============================================================
INSERT INTO ComboItems (ComboId, FurnitureId, Quantity, ItemDiscountAmount) VALUES
(1, 1, 1, 5000.00),
(1, 5, 1, 3000.00),

-- ============================================================
-- INSERT: Coupons
-- ============================================================
INSERT INTO Coupons (CouponCode, Description, DiscountType, DiscountValue, MaxDiscountAmount, MinimumOrderAmount, StartDate, ExpiryDate, IsActive, UsageLimit, CreatedAt) VALUES
('WELCOME10', 'Welcome offer - 10% off on first order', 'Percentage', 10.00, 2000.00, 5000.00, '2026-01-01', '2026-12-31', 1, 50, NOW()),
('FLAT5000', 'Flat ₹5000 off on orders above ₹50000', 'Fixed', 5000.00, NULL, 50000.00, '2026-01-01', '2026-06-30', 1, 20, NOW()),
('SAVE10', 'Save 10% on all furniture items', 'Percentage', 10.00, 5000.00, 10000.00, '2026-03-01', '2026-04-30', 1, 100, NOW()),

-- ============================================================
-- INSERT: CustomerCoupons
-- ============================================================
INSERT INTO CustomerCoupons (CustomerId, CouponId, AssignedDate, RemainingUsage, UsedDate, IsUsed, OrderId) VALUES
(1, 1, NOW(), 0, '2026-03-01 10:30:00', 1, 1),    -- Amit used WELCOME10
(2, 1, NOW(), 1, NULL, 0, NULL),                     -- Sneha assigned WELCOME10
(3, 2, NOW(), 1, NULL, 0, NULL),                     -- Rahul assigned FLAT5000
(4, 2, NOW(), 0, '2026-03-10 16:20:00', 1, 4);      -- Pooja used FLAT5000

-- ============================================================
-- INSERT: Reviews
-- ============================================================
INSERT INTO Reviews (Rating, Comment, Title, CreatedAt, IsApproved, CustomerId, FurnitureId) VALUES
(5, 'Excellent sofa! Very comfortable and looks premium. Worth every penny.', 'Best Sofa Ever!', '2026-03-06 15:30:00', 1, 1, 1),
(4, 'Good office chair with nice lumbar support. Assembly was easy.', 'Great Office Chair', '2026-03-10 09:00:00', 1, 2, 3),
(5, 'Beautiful dining chair. Matches our dining table perfectly.', 'Perfect Match', '2026-03-10 12:00:00', 1, 2, 4),
(4, 'King size bed is very sturdy. Delivery was on time.', 'Sturdy and Comfortable', '2026-03-12 18:00:00', 1, 3, 7),
(3, 'Coffee table looks good but glass needs careful handling.', 'Looks Good, Handle Carefully', '2026-03-14 10:00:00', 1, 5, 5),
(5, 'Wardrobe has ample space. Mirror quality is excellent.', 'Spacious Wardrobe', '2026-03-15 14:00:00', 0, 4, 9);

-- ============================================================
-- INSERT: PaymentTransactions (7 records)
-- ============================================================
INSERT INTO PaymentTransactions (TransactionId, OrderId, Amount, PaymentMethod, PaymentStatus, TransactionDate, Remarks, GatewayResponse, CreatedAt) VALUES
('TXN-20260301-001', 1, 45000.00, 'Cash', 'Completed', '2026-03-05 14:00:00', 'Cash collected on delivery', NULL, NOW()),