USE VegetablesFruits;
GO

PRINT '=== Задание 4 проверка ===';
PRINT '';
PRINT 'Количество овощей:';
SELECT COUNT(*) AS cnt FROM Products WHERE Type = N'овощ';

PRINT 'Количество фруктов:';
SELECT COUNT(*) AS cnt FROM Products WHERE Type = N'фрукт';

PRINT 'Количество по цвету "желтый":';
SELECT COUNT(*) AS cnt FROM Products WHERE Color = N'желтый';

PRINT 'Количество каждого цвета:';
SELECT Color, COUNT(*) AS cnt FROM Products GROUP BY Color ORDER BY Color;

PRINT 'Калорийность ниже 30:';
SELECT Name, Calories FROM Products WHERE Calories < 30 ORDER BY Calories;

PRINT 'Калорийность выше 80:';
SELECT Name, Calories FROM Products WHERE Calories > 80 ORDER BY Calories;

PRINT 'Калорийность 40-60:';
SELECT Name, Calories FROM Products WHERE Calories BETWEEN 40 AND 60 ORDER BY Calories;

PRINT 'Желтые или красные:';
SELECT Name, Type, Color FROM Products WHERE Color = N'желтый' OR Color = N'красный' ORDER BY Color, Name;
GO
