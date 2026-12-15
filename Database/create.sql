-- Creates the tables in a new, empty database.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE dbo.CATEGORIES (
    category_id   int IDENTITY NOT NULL CONSTRAINT PK_CATEGORIES PRIMARY KEY,
    category_name nvarchar(50) NULL
);

CREATE TABLE dbo.PRODUCT (
    product_id   int IDENTITY NOT NULL CONSTRAINT PK_PRODUCT PRIMARY KEY,
    product_name nvarchar(100) NULL,
    price        int NOT NULL,
    category_id  int NULL CONSTRAINT FK_PRODUCT_CATEGORIES REFERENCES dbo.CATEGORIES (category_id),
    description  nvarchar(500) NULL,
    image_url    nvarchar(300) NULL
);

CREATE TABLE dbo.USERS (
    user_id    int IDENTITY NOT NULL CONSTRAINT PK_USERS PRIMARY KEY,
    email      nvarchar(100) NOT NULL CONSTRAINT UQ_USERS_EMAIL UNIQUE,
    first_name nvarchar(50) NULL,
    last_name  nvarchar(50) NULL,
    password   nvarchar(200) NOT NULL
);

CREATE TABLE dbo.ORDERS (
    order_id   int IDENTITY NOT NULL CONSTRAINT PK_ORDERS PRIMARY KEY,
    order_date date NULL,
    order_sum  int NULL,
    user_id    int NULL CONSTRAINT FK_ORDERS_USERS REFERENCES dbo.USERS (user_id)
);

CREATE TABLE dbo.ORDER_ITEM (
    order_item_id int IDENTITY NOT NULL CONSTRAINT PK_ORDER_ITEM PRIMARY KEY,
    product_id    int NULL CONSTRAINT FK_ORDER_ITEM_PRODUCT REFERENCES dbo.PRODUCT (product_id),
    order_id      int NULL CONSTRAINT FK_ORDER_ITEM_ORDERS REFERENCES dbo.ORDERS (order_id),
    quantity      int NULL
);

COMMIT;
