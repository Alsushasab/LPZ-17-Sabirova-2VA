def add(a, b):
    return a + b

def subtract(a, b):
    return a - b

def multiply(a, b):
    # Ошибка исправлена студентом: вместо + стоит *
    return a * b

def divide(a, b):
    if b == 0:
        raise ZeroDivisionError("division by zero")
    return a / b

if __name__ == '__main__':
    print("add(5, 3) =", add(5, 3))