// See https://aka.ms/new-console-template for more information
Product item1 = new Product("keyboard", "60% hall effect keyboard, good fot competitive gaming", 199.99m, "Imagem");

Console.WriteLine(@$"Dados do item 1:
Nome: {item1.Name}
Descrição: {item1.Description}
Preço: {item1.Price}
Estoque: {item1.Stock}
");