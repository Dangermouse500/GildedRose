namespace GildedRoseKata;

public class GildedRose
{
    const string Sulfuras = "Sulfuras, Hand of Ragnaros";
    const string AgedBrie = "Aged Brie";
    const string BackstagePasses = "Backstage passes to a TAFKAL80ETC concert";
    enum Quality { LowestQuality = 0, HighestQuality = 50 };

    IList<Item> Items;
    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    /// <summary>
    /// This was my first pass at updating the code, using variables and constants to improve readability.
    /// </summary>
    public void UpdateQuality()
    {
        string itemName = string.Empty;
        bool itemIsSulfuras = false;
        bool itemIsAgedBrie = false;
        bool itemIsBackstagePasses = false;

        for (var i = 0; i < Items.Count; i++)
        {
            itemName = Items[i].Name;
            itemIsSulfuras = itemName == Sulfuras;
            itemIsAgedBrie = itemName == AgedBrie;
            itemIsBackstagePasses = itemName == BackstagePasses;

            if (!itemIsAgedBrie && !itemIsBackstagePasses)
            {
                if (Items[i].Quality > (int)Quality.LowestQuality)
                {
                    if (!itemIsSulfuras)
                    {
                        Items[i].Quality = Items[i].Quality - 1;
                    }
                }
            }
            else
            {
                if (Items[i].Quality < (int)Quality.HighestQuality)
                {
                    Items[i].Quality = Items[i].Quality + 1;

                    if (itemIsBackstagePasses)
                    {
                        if (Items[i].SellIn < 11)
                        {
                            if (Items[i].Quality < (int)Quality.HighestQuality)
                            {
                                Items[i].Quality = Items[i].Quality + 1;
                            }
                        }

                        if (Items[i].SellIn < 6)
                        {
                            if (Items[i].Quality < (int)Quality.HighestQuality)
                            {
                                Items[i].Quality = Items[i].Quality + 1;
                            }
                        }
                    }
                }
            }

            if (!itemIsSulfuras)
            {
                Items[i].SellIn = Items[i].SellIn - 1;
            }

            if (Items[i].SellIn < 0)
            {
                if (!itemIsAgedBrie)
                {
                    if (!itemIsBackstagePasses)
                    {
                        if (Items[i].Quality > (int)Quality.LowestQuality)
                        {
                            if (!itemIsSulfuras)
                            {
                                Items[i].Quality = Items[i].Quality - 1;
                            }
                        }
                    }
                    else
                    {
                        Items[i].Quality = Items[i].Quality - Items[i].Quality;
                    }
                }
                else
                {
                    if (Items[i].Quality < (int)Quality.HighestQuality)
                    {
                        Items[i].Quality = Items[i].Quality + 1;
                    }
                }
            }
        }
    }

    /// <summary>
    /// My second attempt passing in the items and using common methods when the logic requires.
    /// </summary>
    /// <param name="items"></param>
    public void UpdateQualityv2(IList<Item> items)
    {
        foreach (var item in items)
        {
            bool itemIsAgedBrie = item.Name == "Aged Brie";
            bool itemIsBackstagePasses = item.Name == "Backstage passes to a TAFKAL80ETC concert";
            bool itemIsSulfuras = item.Name == "Sulfuras, Hand of Ragnaros";
            //Assuming Conjured items always start with Conjured
            bool itemIsConjured = item.Name.StartsWith("Conjured");

            //"Sulfuras", being a legendary item, never has to be sold or decreases in Quality
            if (!itemIsSulfuras)
            {
                //"Aged Brie" actually increases in Quality the older it gets
                if (itemIsAgedBrie)
                {
                    IncreaseQuality(item);
                }
                else if (itemIsBackstagePasses)
                {
                    IncreaseQuality(item);

                    //Quality increases by 2 when there are 10 days or less
                    if (item.SellIn < 11)
                        IncreaseQuality(item);

                    //Quality increases by 3 when there are 5 days or less
                    if (item.SellIn < 6)
                        IncreaseQuality(item);
                }
                else
                {
                    //At the end of each day our system lowers both values for every item
                    //ReduceQuality(item);

                    //"Conjured" items degrade in Quality twice as fast as normal items
                    ReduceQualityv2(item, itemIsConjured ? 2 : 1);
                }
            }

            //At the end of each day our system lowers both values for every item
            if (!itemIsSulfuras)
                item.SellIn--;

            // Update quality after expiration
            if (item.SellIn < 0)
            {
                if (itemIsAgedBrie)
                {
                    IncreaseQuality(item);
                }
                else if (itemIsBackstagePasses)
                {
                    //Quality drops to 0 after the concert
                    item.Quality = 0;
                }
                else if (!itemIsSulfuras)
                {
                    //Once the sell by date has passed, Quality degrades twice as fast
                    //ReduceQuality(item);

                    //"Conjured" items degrade in Quality twice as fast as normal items
                    ReduceQualityv2(item, itemIsConjured ? 2 : 1);
                }
            }
        }
    }

    private static void IncreaseQuality(Item item)
    {
        //The Quality of an item is never more than 50
        if (item.Quality < (int)Quality.HighestQuality)
            item.Quality++;
    }

    /// <summary>
    /// This has been superceded by v2 after adding Conjured item functionality
    /// </summary>
    /// <param name="item"></param>
    private static void ReduceQuality(Item item)
    {
        //The Quality of an item is never negative
        if (item.Quality > (int)Quality.LowestQuality)
            item.Quality--;
    }

    /// <summary>
    /// Added for Conjured item functionality. I have assumed I can subtract the amount rather than multiply.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="amountToReduce">For Conjured items, this is 2, otherwise 1</param>
    private static void ReduceQualityv2(Item item, int amountToReduce)
    {
        //The Quality of an item is never negative
        if (item.Quality > (int)Quality.LowestQuality)
        {
            if (amountToReduce > item.Quality)
            {
                //This is to prevent a negative quality value
                item.Quality = 0;
            }
            else
                item.Quality = item.Quality - amountToReduce;
        }
    }

    //There are numerous methods, I was hoping the above is readable and clean enough.
    //Because there is a fair bit of Backstage pass specific logic, we could create a method just for that, something like below..

    private void UpdateBackstagePass(Item item)
    {
        if (item.SellIn < 0)
        {
            item.Quality = 0;
            return;
        }

        item.Quality += 1;

        if (item.SellIn < 11)
            item.Quality += 1;

        if (item.SellIn < 6)
            item.Quality += 1;

        IncreaseQuality(item);
    }
}