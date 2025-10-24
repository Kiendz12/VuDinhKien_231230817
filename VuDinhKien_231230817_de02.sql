CREATE DATABASE VuDinhKien_231230817_de02;
GO
USE VuDinhKien_231230817_de02;
GO



CREATE TABLE vdkCatalog (
vdkId INT IDENTITY(1,1) PRIMARY KEY,
vdkCateName NVARCHAR(200) NOT NULL,
vdkCatePrice FLOAT NOT NULL,
vdkCateQty INT NOT NULL,
vdkPicture NVARCHAR(500) NULL,
vdkCateActive BIT NOT NULL
);
GO



INSERT INTO vdkCatalog (vdkCateName, vdkCatePrice, vdkCateQty, vdkPicture, vdkCateActive)
VALUES
('Bút bi xanh', 150.0, 20, 'butbi.jpg', 1),
('Vở kẻ ngang', 200.0, 50, 'vo.jpg', 1),
('Thông tin sinh viên: Vũ Đình Kiên - MSSV: 231230817', 100.0, 1, 'avatar.jpg', 1);
GO