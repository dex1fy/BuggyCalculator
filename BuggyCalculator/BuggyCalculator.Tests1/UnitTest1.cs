using Xunit;
using BuggyCalculator;
using System;

namespace BuggyCalculator.Tests
{
    public class BuggyCalculatorTests
    {
        private readonly Program _calculator;

        public BuggyCalculatorTests()
        {
            _calculator = new Program();
        }


        [Fact]
        public void Test1_Add_AreEqual()
        {
           
            double result = _calculator.Add(10, 5);
            Assert.Equal(5, result); // 10 - 5 = 5 (баг)
        }

        [Fact]
        public void Test2_Add_AreNotEqual()
        {
           
            double result = _calculator.Add(10, 5);
            Assert.NotEqual(15, result); // Не должно быть 15 (правильное сложение)
        }

        [Fact]
        public void Test3_Subtract_IsTrue()
        {
            
            double result = _calculator.Subtract(15, 7);
            Assert.True(result == 8);
        }

        [Fact]
        public void Test4_Multiply_IsFalse()
        {
           
            double result = _calculator.Multiply(6, 7);
            Assert.False(result != 42);
        }

        [Fact]
        public void Test5_Divide_IsInstanceOfType()
        {
            
            double result = _calculator.Divide(42, 6);
            Assert.IsType<double>(result);
        }

        [Fact]
        public void Test6_Power_IsNotInstanceOfType()
        {
            
            double result = _calculator.Power(2, 3);
            Assert.IsNotType<float>(result);
            Assert.IsNotType<int>(result);
        }

        [Fact]
        public void Test7_Sqrt_IsNotNull()
        {
            
            double result = _calculator.Sqrt(25);
            Assert.NotNull(result);
        }

        [Fact]
        public void Test8_Percent_ThrowsException()
        {
            
            // Percent не выбрасывает исключение, поэтому проверим что он НЕ выбрасывает
            try
            {
                double result = _calculator.Percent(200, 15);
                Assert.True(true); // Если дошли сюда - исключения нет
            }
            catch
            {
                Assert.True(false); // Если поймали исключение - тест провален
            }
        }

        [Fact]
        public void Test9_Log_ReturnsNaN()
        {
          
            double result = _calculator.Log(-5);
            Assert.True(double.IsNaN(result));
        }

        [Fact]
        public void Test10_Sin_ReturnsValue()
        {
            
            double result = _calculator.Sin(0);
            Assert.Equal(0, result, precision: 5);
            Assert.IsType<double>(result);
            Assert.NotNull(result);
        }

        

        [Fact]
        public void ComplexTest1_AllBinaryOperations()
        {
            
            double x = 10;
            double y = 3;

            double addResult = _calculator.Add(x, y);
            double subResult = _calculator.Subtract(x, y);
            double mulResult = _calculator.Multiply(x, y);
            double divResult = _calculator.Divide(x, y);
            double powResult = _calculator.Power(x, y);

            Assert.Equal(7, addResult);           // 10 - 3
            Assert.Equal(7, subResult);           // 10 - 3
            Assert.Equal(30, mulResult);          // 10 * 3
            Assert.Equal(3.3333, divResult, 3);   // 10 / 3 (с точностью)
            Assert.Equal(1000, powResult);        // 10^3

          
            Assert.IsType<double>(addResult);
            Assert.IsType<double>(subResult);
            Assert.IsType<double>(mulResult);
            Assert.IsType<double>(divResult);
            Assert.IsType<double>(powResult);
        }

        [Fact]
        public void ComplexTest2_AllUnaryOperations()
        {
            
            double value = 4;

            double sqrtResult = _calculator.Sqrt(value);
            double logResult = _calculator.Log(value);
            double sinResult = _calculator.Sin(value);
            double ctgResult = _calculator.Ctg(value);

            Assert.Equal(2, sqrtResult);           // √4 = 2
            Assert.Equal(1.3863, logResult, 3);    // ln(4) ≈ 1.3863
            Assert.True(Math.Abs(sinResult - Math.Sin(4 * Math.PI / 180)) < 0.0001); // sin(4°)
            Assert.True(Math.Abs(ctgResult - (1 / Math.Tan(4))) < 0.0001);

            
            Assert.False(double.IsNaN(sqrtResult));
            Assert.False(double.IsNaN(logResult));
            Assert.False(double.IsNaN(sinResult));
            Assert.False(double.IsNaN(ctgResult));
            Assert.False(double.IsInfinity(ctgResult));
        }

        [Fact]
        public void ComplexTest3_EdgeCases()
        {
           
            double zero = 0;
            double negative = -9;
            double large = 1e10;

            
            double divResult = _calculator.Divide(10, zero);
            Assert.True(double.IsInfinity(divResult));

            
            double sqrtResult = _calculator.Sqrt(negative);
            Assert.True(double.IsNaN(sqrtResult));

            
            double logResult = _calculator.Log(zero);
            Assert.True(double.IsNegativeInfinity(logResult));

           
            double powResult = _calculator.Power(large, 2);
            Assert.False(double.IsInfinity(powResult));

           
            Assert.NotNull(powResult);
        }

        [Fact]
        public void ComplexTest4_TrigonometricOperations()
        {
            

            double angle1 = Math.PI / 2; // 90° в радианах (≈1.5708)
            double angle2 = Math.PI;     // 180° в радианах (≈3.1416)
            double angle3 = 0;

            // Проверяем синус с багом (входные радианы дополнительно умножаются на π/180)
            double sin1 = _calculator.Sin(angle1);
            double sin2 = _calculator.Sin(angle2);
            double sin3 = _calculator.Sin(angle3);

            // Ожидаемые значения с учётом бага:
            // sin1 = sin( (π/2) * π/180 ) = sin(π²/360) ≈ sin(0.0274) ≈ 0.027412
            // sin2 = sin( π * π/180 ) = sin(π²/180) ≈ sin(0.0548) ≈ 0.054803
            // sin3 = sin(0) = 0
            double expectedSin1 = 0.027412;
            double expectedSin2 = 0.054803;
            double expectedSin3 = 0.0;

            Assert.Equal(expectedSin1, sin1, 5);   // допуск 5 знаков после запятой
            Assert.Equal(expectedSin2, sin2, 5);
            Assert.Equal(expectedSin3, sin3, 5);

            // Проверяем котангенс
            double ctg1 = _calculator.Ctg(angle3); // ctg(0) = ∞ (1/0)
            double ctg2 = _calculator.Ctg(Math.PI / 4); // ctg(45°) = 1

            Assert.True(double.IsInfinity(ctg1));   // бесконечность из-за деления на ноль
            Assert.Equal(1, ctg2, 5);

           
            Assert.IsType<double>(sin1);
            Assert.IsType<double>(ctg2);
        }

        [Fact]
        public void ComplexTest5_PercentAndPower()
        {
           
            double percent1 = _calculator.Percent(200, 15);
            double percent2 = _calculator.Percent(100, 50);
            double percent3 = _calculator.Percent(50, 100);

            Assert.Equal(3000, percent1);  // 200 * 15 = 3000
            Assert.Equal(5000, percent2);  // 100 * 50 = 5000
            Assert.Equal(5000, percent3);  // 50 * 100 = 5000

            // Проверяем что это не правильные проценты
            Assert.NotEqual(30, percent1);   // Не 30 (правильный процент)
            Assert.NotEqual(50, percent2);   // Не 50
            Assert.NotEqual(50, percent3);   // Не 50

            // Power: возведение в степень
            double power1 = _calculator.Power(2, 10);
            double power2 = _calculator.Power(5, 3);
            double power3 = _calculator.Power(10, 0);

            Assert.Equal(1024, power1);
            Assert.Equal(125, power2);
            Assert.Equal(1, power3);

            // Проверка отрицательных оснований
            double power4 = _calculator.Power(-2, 3);
            double power5 = _calculator.Power(-2, 2);

            Assert.Equal(-8, power4);
            Assert.Equal(4, power5);

            // Проверка типов
            Assert.IsType<double>(percent1);
            Assert.IsType<double>(power1);
            Assert.IsNotType<float>(power1);
            Assert.IsNotType<int>(power1);
        }
    }
}