-- Tabela de usuários usada pelo login (JWT) e pelo CRUD de exemplo.
-- Rode no banco CineSenai caso ela ainda não exista.

USE CineSenai;
GO

IF OBJECT_ID('dbo.Usuario', 'U') IS NULL
BEGIN
    CREATE TABLE Usuario (
        IdUsuario UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Nome      VARCHAR(100) NOT NULL,
        Email     VARCHAR(100) NOT NULL UNIQUE,
        Senha     VARCHAR(100) NOT NULL,
        Perfil    VARCHAR(20)  NOT NULL  -- 'Admin' ou 'Comum'
    );

    INSERT INTO Usuario (Nome, Email, Senha, Perfil) VALUES
    ('Administrador', 'admin@cinesenai.com', '123456', 'Admin'),
    ('Aluno Teste',   'aluno@cinesenai.com', '123456', 'Comum');
END
GO
