using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerSession
{
    public CustomerData data;
    public Order order;

    public CustomerSession(CustomerData data, Order order)
    {
        this.data = data;
        this.order = order;
    }

    public string Name => data.customerName;
    public string GetFarewell(bool success) => data.GetRandomFarewell(success);
}