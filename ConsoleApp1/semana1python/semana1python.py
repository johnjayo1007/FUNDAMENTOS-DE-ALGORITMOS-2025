def ejer1():
    print("\"JOHN\"")

def ejer2():
    num1 = int(input("Ingrese numero 1: "))
    num2 = int(input("Ingrese numero 2: "))

    print("\nSuma: ", (num1+num2))
    print("Resta: ", (num1-num2))
    print("Multiplicacion: ", (num1*num2))
    print("Division: ", (num1/num2))

def ejer4():
    num = float(input("Ingrese un numero decimal: "))
    import math
     
    raiz2 = math.sqrt(num)
    redo = round(num,3)
    cubo = math.pow(num,3)
    raiz3 = math.pow (num, 1/3)

    print("\nRaiz 2: ", raiz2)
    print("Redondeado: ", redo)
    print("Al cubo ", cubo)
    print("Raiz 3: ", raiz3)
     

ejer4()

    


