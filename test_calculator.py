import unittest
from calculator import add, subtract, multiply, divide

class TestCalculator(unittest.TestCase):

    def test_add(self):
        """Тест №1: Сложение"""
        self.assertEqual(add(2, 3), 5)
        self.assertEqual(add(-1, 1), 0)

    def test_subtract(self):
        """Тест №2: Вычитание"""
        self.assertEqual(subtract(10, 3), 7)
        self.assertEqual(subtract(5, 5), 0)

    def test_multiply(self):
        """Тест №3: Умножение"""
        self.assertEqual(multiply(4, 3), 12)
        self.assertEqual(multiply(-2, 3), -6)

    def test_divide(self):
        """Тест №4: Деление"""
        self.assertEqual(divide(10, 2), 5.0)
        self.assertEqual(divide(7, 2), 3.5)

    def test_divide_by_zero(self):
        """Тест №5: Деление на ноль"""
        with self.assertRaises(ZeroDivisionError):
            divide(5, 0)

    def test_edge_cases(self):
        """Тест №6: Граничные случаи (большие числа)"""
        # Большие числа
        self.assertEqual(add(10**9, 10**9), 2 * 10**9)
        # Смена знака
        self.assertEqual(subtract(5, 5), 0)


if __name__ == '__main__':
    unittest.main()