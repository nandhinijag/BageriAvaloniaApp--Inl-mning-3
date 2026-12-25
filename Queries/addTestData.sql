-- Suppliers
INSERT INTO suppliers
(suppliername, contactperson, email, phone)
VALUES
('ICA', 'John Andersson', 'ICA@mail.com', '031-3333333'),
('Lidl', 'Mary Paul', 'lidl@mail.com', '031-4444444'),
('Coop', 'Sara Olsson', 'cln@mail.com', '031-6565656'),
('Willys', 'Carl Petersson', 'willys@mail.com', '031-5666666');

-- Cities
INSERT INTO cities (cityname)
VALUES
('Mölndal');


INSERT INTO cities (cityname)
VALUES
('Göteborg'),
('Kungsbacka');

-- Postal Codes
INSERT INTO postalcodes (postalcode, city_id)
VALUES
('42246', 1),
('42243', 1),
('43401', 2);

INSERT INTO postalcodes (postalcode, city_id)
VALUES
('43430',2),
('43432',2),
('43130',3),
('43131',3),
('43135',3);
-- Addresses
INSERT INTO addresses (addressline, postalcode_id)
VALUES
('Transportgatan 19', 1),
('Industrigatan 7', 2),
('Lillagatan 7', 3),
('Verkstadsgatan 7', 3);

-- Supplier Addresses
INSERT INTO supplieraddresses (supplier_id, address_id)
VALUES
(1, 1),
(1, 2),
(2, 2),
(3, 3),
(4, 4);

-- Raw Materials
INSERT INTO rawmaterials
(itemnumber, itemname, quantityinstock, priceperkg, supplier_id)
VALUES
('101', 'Flour', 20, 30.00, 1),
('102', 'Sugar', 25, 20.00, 2),
('103', 'Milk', 20, 10.00, 3),
('104', 'Egg', 10, 40.00, 4),
('105', 'Butter', 5, 40.00, 1),
('106', 'Chocolate', 10, 300.00, 2);

SELECT
    p.postalcode,
    p.city_id,
    c.cityname
FROM postalcodes p
JOIN cities c ON p.city_id = c.id
WHERE p.postalcode = '43135';

SELECT
    p.id,
    p.code,
    p.city_id,
    c.name AS city_name
FROM postalcodes p
LEFT JOIN cities c ON p.city_id = c.id
WHERE p.code = '43135';