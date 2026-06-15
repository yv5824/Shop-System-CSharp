using BO;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BlImplementation
{
    internal class OrderImplementation : BlApi.IOrder
    {
        private readonly DalApi.IDal _dal = DalApi.Factory.Get;

        public List<BO.SaleInProduct> AddProductToOrder(BO.Order order, int id, int amount)
        {
            DO.Product? doProduct;
            try
            {
                doProduct = _dal.Product.Read(id);
                if (doProduct == null)
                    throw new Exception($"מוצר עם ברקוד {id} לא נמצא במערכת.");
            }
            catch (Exception ex)
            {
                throw new Exception($"שגיאה בגישה לנתוני מוצר {id}", ex);
            }

            if (order.Items == null) order.Items = new List<BO.ProductInOrder>();

            var productInOrder = order.Items.FirstOrDefault(p => p.id == id);

            if (productInOrder == null)
            {
                productInOrder = new BO.ProductInOrder
                {
                    id = id,
                    name = doProduct.Name,
                    price = doProduct.Price,
                    amount = amount,
                    listOperation = new List<BO.SaleInProduct>()
                };
                order.Items.Add(productInOrder);
            }
            else
            {
                productInOrder.amount += amount;
                if (productInOrder.amount <= 0)
                {
                    order.Items.Remove(productInOrder);
                    CalcTotalPrice(order);
                    return new List<BO.SaleInProduct>();
                }
            }

            SearchSaleForProduct(productInOrder, order.ifFavorite);
            CalcTotalPriceForProduct(productInOrder);
            CalcTotalPrice(order);

            return productInOrder.listOperation!;
        }

        public void SearchSaleForProduct(BO.ProductInOrder productInOrder, bool ifFavorite)
        {
            productInOrder.listOperation = new List<BO.SaleInProduct>();
            var relevantSales = _dal.Sale.ReadAll(s => s!.idProduct == productInOrder.id);

            foreach (var sale in relevantSales)
            {
                if (sale == null) continue;
                if (DateTime.Now >= sale.start && DateTime.Now <= sale.end)
                {
                    if (!sale.IsClubMemberOnly || ifFavorite)
                    {
                        if (productInOrder.amount >= sale.amountToGetSale)
                        {
                            int timesToApply = productInOrder.amount / sale.amountToGetSale;
                            productInOrder.listOperation.Add(new BO.SaleInProduct
                            {
                                idSale = sale.id,
                                amountSale = timesToApply,
                                priceSale = sale.priceSale,
                                isFor = sale.IsClubMemberOnly
                            });
                        }
                    }
                }
            }
        }

        public void CalcTotalPriceForProduct(BO.ProductInOrder productInOrder)
        {
            int remainingAmount = productInOrder.amount;
            double total = 0;

            foreach (var appliedSale in productInOrder.listOperation!)
            {
                var originalSale = _dal.Sale.Read(appliedSale.idSale);
                if (originalSale != null)
                {
                    total += appliedSale.amountSale * appliedSale.priceSale;
                    remainingAmount -= (appliedSale.amountSale * originalSale.amountToGetSale);
                }
            }

            total += remainingAmount * productInOrder.price;
            productInOrder.endPrice = total;
        }

        public void CalcTotalPrice(BO.Order order)
        {
            order.endPrice = order.Items?.Sum(i => i.endPrice) ?? 0;
        }

        public void DoOrder(BO.Order order)
        {
            if (order.Items == null) return;

            foreach (var item in order.Items)
            {
                var doProduct = _dal.Product.Read(item.id);
                if (doProduct != null)
                {
                    var updatedProduct = doProduct with { Price = doProduct.Price - item.amount };
                    _dal.Product.Update(updatedProduct);
                }
            }
        }
    }
}