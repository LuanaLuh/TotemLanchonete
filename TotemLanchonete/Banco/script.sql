CREATE DATABASE IF NOT EXISTS bd_totem;

USE bd_totem;
CREATE TABLE categoria (
    id_categoria INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL
);



CREATE TABLE produto (
    id_produto INT AUTO_INCREMENT PRIMARY KEY,
    id_categoria INT NOT NULL,
    nome VARCHAR(100) NOT NULL,
    descricao VARCHAR(255),
    preco DECIMAL(10,2) NOT NULL,
    imagem LONGBLOB,
    FOREIGN KEY (id_categoria)
        REFERENCES categoria(id_categoria)
);

CREATE TABLE pedido (
    id_pedido INT AUTO_INCREMENT PRIMARY KEY,
    data_pedido DATETIME DEFAULT CURRENT_TIMESTAMP,
    valor_total DECIMAL(10,2) NOT NULL
    );


CREATE TABLE item_pedido (
    id_item_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido INT NOT NULL,
    id_produto INT NOT NULL,
    quantidade INT NOT NULL,
    preco_unitario DECIMAL(10,2) NOT NULL,
    subtotal DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (id_pedido) REFERENCES pedido(id_pedido),
    FOREIGN KEY (id_produto) REFERENCES produto(id_produto)
);

INSERT INTO categoria (nome) VALUES
('Lanches'),
('Acompanhamentos'),
('Bebidas'),
('Sobremesas');


INSERT INTO produto (nome, descricao, preco, imagem, id_categoria) VALUES
('X-Burger', 'Hambúrguer com queijo.', 22.90, NULL, 1),
('X-Bacon', 'Hambúrguer e queijo cheddar.', 25.90, NULL, 1),
('Batata Frita', 'Porção individual.', 12.50, NULL, 2),
('Refrigerante Lata', 'Lata 350ml bem gelada.', 6.50, NULL, 3),
('Sorvete', 'Sobremesa gelada de casquinha .', 9.90, NULL, 4),
('Brownie', 'Brownie macio de chocolate.', 11.00, NULL, 4);