using HomeTask1;

User user1 = new User(123, "Umut", "umut@gmail.com");
User user2 = new User(213, "Feqan", "feqan@gmail.com");
User user3 = new User(111, "Aliye", "aliye@gmail.com");
User user4 = new User(119, "Aysel", "aysel@gmail.com");
User user5 = new User(101, "Esref", "esref@gmail.com");
UserService userService = new UserService();
userService.Create(user1);
userService.Create(user2);
userService.Create(user3);
userService.Create(user4);
userService.Create(user5);

Console.WriteLine(" ");
Console.Write("Id-esasli axtaris --- ");
Console.WriteLine(userService.GetById(111));
Console.WriteLine(" ");
Console.WriteLine("Butun istifadeciler:");
userService.GetAll();
Console.WriteLine("Silinen istifadecilerden sonra qalan istifadeciler:");
userService.Delete(101);
userService.GetAll();