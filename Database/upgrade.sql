-- Upgrades an EXISTING database to the current model and keeps its data. Back up first.
-- Any failure (for example, text that is not a number) rolls everything back.
-- If order_date holds dates such as 14/05/2025, uncomment the next line:
-- SET DATEFORMAT dmy;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

ALTER TABLE dbo.ORDERS ALTER COLUMN order_date date NULL;
ALTER TABLE dbo.ORDERS ALTER COLUMN order_sum int NULL;
ALTER TABLE dbo.ORDER_ITEM ALTER COLUMN quantity int NULL;
ALTER TABLE dbo.PRODUCT ALTER COLUMN price int NULL;
IF COLUMNPROPERTY(OBJECT_ID(N'dbo.USERS'), N'email', 'Precision') < 100
    ALTER TABLE dbo.USERS ALTER COLUMN email nvarchar(100) NULL;
ALTER TABLE dbo.USERS ALTER COLUMN password nvarchar(200) NULL;
ALTER TABLE dbo.USERS ALTER COLUMN first_name nvarchar(50) NULL;
ALTER TABLE dbo.USERS ALTER COLUMN last_name nvarchar(50) NULL;
ALTER TABLE dbo.CATEGORIES ALTER COLUMN category_name nvarchar(50) NULL;
ALTER TABLE dbo.PRODUCT ALTER COLUMN product_name nvarchar(100) NULL;
ALTER TABLE dbo.PRODUCT ALTER COLUMN description nvarchar(500) NULL;
ALTER TABLE dbo.PRODUCT ALTER COLUMN image_url nvarchar(300) NULL;

-- Remove the padding left by the old fixed-length columns.
UPDATE dbo.USERS SET email = RTRIM(email), password = RTRIM(password), first_name = RTRIM(first_name), last_name = RTRIM(last_name);
UPDATE dbo.CATEGORIES SET category_name = RTRIM(category_name);
UPDATE dbo.PRODUCT SET product_name = RTRIM(product_name), description = RTRIM(description), image_url = RTRIM(image_url);

-- Fails (and rolls back) if two users share an email; fix those rows first.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_USERS_EMAIL' AND object_id = OBJECT_ID(N'dbo.USERS'))
    CREATE UNIQUE INDEX UQ_USERS_EMAIL ON dbo.USERS (email);

-- IDENTITY cannot be added to an existing column, so IDs come from sequences instead.
DECLARE @table sysname, @column sysname, @next int, @sql nvarchar(max);
DECLARE ids CURSOR LOCAL STATIC FOR
    SELECT t, c FROM (VALUES
        (N'CATEGORIES', N'category_id'), (N'PRODUCT', N'product_id'), (N'USERS', N'user_id'),
        (N'ORDERS', N'order_id'), (N'ORDER_ITEM', N'order_item_id')) AS v (t, c)
    WHERE COLUMNPROPERTY(OBJECT_ID(N'dbo.' + t), c, 'IsIdentity') = 0
      AND OBJECT_ID(N'dbo.SEQ_' + t) IS NULL;
OPEN ids;
FETCH NEXT FROM ids INTO @table, @column;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'SELECT @next = ISNULL(MAX(' + @column + N'), 0) + 1 FROM dbo.' + @table;
    EXEC sp_executesql @sql, N'@next int OUTPUT', @next OUTPUT;
    SET @sql = N'CREATE SEQUENCE dbo.SEQ_' + @table + N' AS int START WITH ' + CAST(@next AS nvarchar(20));
    EXEC (@sql);
    SET @sql = N'ALTER TABLE dbo.' + @table + N' ADD CONSTRAINT DF_' + @table + N'_ID DEFAULT (NEXT VALUE FOR dbo.SEQ_' + @table + N') FOR ' + @column;
    EXEC (@sql);
    FETCH NEXT FROM ids INTO @table, @column;
END
CLOSE ids;
DEALLOCATE ids;

COMMIT;
