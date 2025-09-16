namespace Task1_1_refactoring
{
    public class ShoppingCartService
    {
        //Основной метод - Рассчитать итоговую стоимость корзины 
        static decimal CalculateTotalPrice(List<decimal> itemPrices, string customerType)
        {
            decimal baseSum = BaseSum(itemPrices);
            decimal discount = baseSum * 0.05m;
            decimal finalPrice = CalculateFinalPrice(baseSum, discount);

            //Вычисляем базовую сумму
            static decimal BaseSum(List<decimal> itemPrices)
            {
                return itemPrices.Sum();
            }

            //Применение скидки
            static decimal CalculateFinalPrice(decimal baseSum, decimal discount)
            {
                return baseSum - discount;
            }

            Console.WriteLine($"Базовая сумма:{baseSum}, Размер скидки:{discount}, Итог:{finalPrice}");
            return finalPrice;
        }

        //Второй метод - Рассчитать итоговую стоимость для корзины с учетом количества товаров
        public decimal CalculateTotalPriceWithQuantities(string customerType, Dictionary<decimal, int> itemsWithQuantities)
        {
            List<decimal> allPrices = itemsWithQuantities
                .SelectMany(p =>
                Enumerable.Repeat(p.Key, p.Value))
                .ToList();
            return CalculateTotalPrice(allPrices, customerType);
        }
    }
}