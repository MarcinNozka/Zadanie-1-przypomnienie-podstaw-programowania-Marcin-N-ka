def zadanie_1():
        a = float(input("Podaj 1 liczbę: "))
        b = float(input("Podaj 2 liczbę: "))
        operation = input("Wybierz działanie (+, -, *, /): ")
        if operation == '+':
            print(f"Wynik: {a+b}")
        elif operation == '-':
            print(f"Wynik: {a-b}")
        elif operation == '*':
            print(f"Wynik: {a*b}")
        elif operation == '/':
            if b!=0:
                print(f"Wynik: {a/b}")
            else:
                print("Nie można podzielić przez 0")
        else:
            print("Nieznana operacja.")

def zadanie_2():
        tryb = input("Co chcesz przeliczyć? (C/F): ").upper()
        temp = float(input("Temperatura: "))
        match tryb:
            case 'C': print(f"{temp}°C = {temp * 1.8 + 32}°F")
            case 'F': print(f"{temp}°F = {(temp - 32) / 1.8}°C")

def zadanie_3():
        n = int(input("Ile ocen? "))
        oceny = [float(input(f"Ocena {i+1}: ")) for i in range(n)]
        srednia = sum(oceny) / n
        print(f"Średnia: {srednia}\n{'Uczeń zdał.' if srednia >= 3.0 else 'Uczeń nie zdał.'}")

while True:
    print("--------------")
    print("1. Kalkulator")
    print("2. Konwerter")
    print("3. Oceny")
    print("0. Wyjście")
    match input("Wybór: "):
        case '1': zadanie_1()
        case '2': zadanie_2()
        case '3': zadanie_3()
        case '0': break