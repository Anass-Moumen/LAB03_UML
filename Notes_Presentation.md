# Notes pour la présentation / démo / Q&A (à ne pas rendre)

## Déroulé (2-3 min)
1. "My project is called Lab3Uml. It's a C# console application with a class called Book."
2. Montrer Program.cs : template classique complet, namespace renommé de MyApp en Lab3Uml.
3. Montrer Book.cs : propriétés -> constructeurs -> méthodes.
4. Lancer (F5) et commenter la sortie :
   - 3 livres créés (2 avec le constructeur à paramètres, 1 avec le constructeur par défaut)
   - prix négatif refusé par la validation de Price
   - emprunt réussi, puis refusé (déjà emprunté), retour
   - remise de 20 %
   - temps de lecture avec / sans paramètre optionnel
   - liste via ToString(), puis compteur static = 3

## Questions probables (réponses en anglais)
- Field vs property? A field stores the data; a property controls access to it with get/set (here Price validates the value).
- Why `private set` on IsAvailable? Encapsulation: it can only change through Borrow() and Return(), not from outside.
- Why two constructors? Constructor overloading: create a book with or without initial values.
- What does `static` mean? bookCount belongs to the class, shared by all objects. GetBookCount() is called on the class: Book.GetBookCount().
- Why `override` ToString()? Every class inherits from Object; I redefine ToString() so Console.WriteLine(book) prints "Title by Author".
- What is `this`/an object? An object is an instance of a class, created with `new`.
- `internal` class? Accessible only inside this project (assembly).
- Optional parameter? pagesPerHour has a default value of 30, so the argument can be omitted.
