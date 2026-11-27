
using Amiasea.Tannin.Data.Core;
using Amiasea.Tannin.Data.Core.Entity;
using Microsoft.EntityFrameworkCore;

namespace Amiasea.Tannin.Seed.Core;

public sealed class Worker(
    IDbContextFactory<CoreDbContext> contextFactory,
    ILogger<Worker> logger)
{
    private sealed record ProductSeed(string Name, decimal Price);

    private sealed record CartItemSeed(string ProductName, int Quantity);

    private sealed record CartSeed(
        Guid Id,
        CartItemSeed[] Items);

    private sealed record SeedResult(int Inserted, int Existing);

    private static readonly ProductSeed[] Products =
    [
        // Electronics
        new("Wireless Mechanical Keyboard", 129.99m),
        new("Ergonomic Wireless Mouse", 79.95m),
        new("Ultra-Wide Monitor 34 Inch", 649.99m),
        new("USB-C Docking Station", 189.50m),
        new("Noise-Cancelling Headphones", 249.99m),
        new("Portable Bluetooth Speaker", 89.99m),
        new("4K Webcam", 119.00m),
        new("External SSD 2TB", 159.99m),
        new("USB-C Charging Cable", 12.99m),
        new("65W GaN Charger", 44.95m),

        // Computing
        new("Developer Laptop 14 Inch", 1499.00m),
        new("Desktop Workstation", 2499.00m),
        new("Mini PC 16GB RAM", 599.99m),
        new("DDR5 Memory 32GB", 109.99m),
        new("NVMe SSD 1TB", 89.99m),
        new("Mechanical Keyboard Keycap Set", 39.99m),
        new("Laptop Stand Aluminum", 54.95m),
        new("Thunderbolt 4 Cable", 34.99m),

        // Office
        new("Standing Desk", 549.00m),
        new("Ergonomic Office Chair", 699.00m),
        new("Desk Lamp LED", 42.50m),
        new("Whiteboard 36 Inch", 79.00m),
        new("Monitor Arm Dual", 119.99m),
        new("Cable Management Kit", 19.95m),
        new("Notebook Hardcover", 14.99m),
        new("Gel Pen Set", 8.99m),

        // Home
        new("Smart Thermostat", 199.99m),
        new("Smart LED Bulb 4-Pack", 29.99m),
        new("Robot Vacuum", 399.00m),
        new("Air Purifier", 229.99m),
        new("Digital Kitchen Scale", 24.95m),
        new("Stainless Steel Water Bottle", 27.50m),

        // Outdoor
        new("Hiking Backpack 40L", 119.99m),
        new("Insulated Camping Mug", 18.50m),
        new("LED Camping Lantern", 34.99m),
        new("Portable Solar Charger", 89.00m),
        new("Compact Binoculars", 74.99m),

        // Miscellaneous and edge cases
        new("Basic USB Adapter", 4.99m),
        new("Premium USB Adapter", 49.99m),
        new("Replacement Mouse Feet", 6.50m),
        new("DisplayPort Adapter", 0.99m),
        new("Professional Calibration Tool", 1999.99m),
        new("Limited Edition Desk Clock", 999.00m),
        new("Sample Product", 0.00m),
        new("Precision Screwdriver Set", 25.00m),
        new("Universal Travel Adapter", 31.75m),
        new("Wireless Charging Pad", 22.99m),
        new("Portable Monitor 15 Inch", 279.99m),
        new("Network Switch 8-Port", 69.99m),
        new("Wi-Fi 7 Router", 349.99m)
    ];

    private static readonly CartSeed[] Carts =
    [
        // Empty cart
        new(
            Guid.Parse("10000000-0000-0000-0000-000000000001"),
            []),

        // Single-item cart
        new(
            Guid.Parse("10000000-0000-0000-0000-000000000002"),
            [
                new("Wireless Mechanical Keyboard", 1)
            ]),

        // Small shopping cart
        new(
            Guid.Parse("10000000-0000-0000-0000-000000000003"),
            [
                new("Ergonomic Wireless Mouse", 1),
                new("USB-C Charging Cable", 2),
                new("65W GaN Charger", 1)
            ]),

        // Computing workstation
        new(
            Guid.Parse("10000000-0000-0000-0000-000000000004"),
            [
                new("Developer Laptop 14 Inch", 1),
                new("Ultra-Wide Monitor 34 Inch", 2),
                new("USB-C Docking Station", 1),
                new("Mechanical Keyboard Keycap Set", 1),
                new("Ergonomic Wireless Mouse", 1)
            ]),

        // Home office
        new(
            Guid.Parse("10000000-0000-0000-0000-000000000005"),
            [
                new("Standing Desk", 1),
                new("Ergonomic Office Chair", 1),
                new("Monitor Arm Dual", 2),
                new("Desk Lamp LED", 1),
                new("Cable Management Kit", 3)
            ]),

        // Multiple quantities
        new(
            Guid.Parse("10000000-0000-0000-0000-000000000006"),
            [
                new("USB-C Charging Cable", 10),
                new("Smart LED Bulb 4-Pack", 5),
                new("Notebook Hardcover", 12),
                new("Gel Pen Set", 8)
            ]),

        // Large cart
        new(
            Guid.Parse("10000000-0000-0000-0000-000000000007"),
            [
                new("Developer Laptop 14 Inch", 2),
                new("External SSD 2TB", 3),
                new("Noise-Cancelling Headphones", 2),
                new("Portable Monitor 15 Inch", 2),
                new("Thunderbolt 4 Cable", 4),
                new("Wireless Charging Pad", 3),
                new("Network Switch 8-Port", 1),
                new("Wi-Fi 7 Router", 1),
                new("Precision Screwdriver Set", 2)
            ]),

        // Outdoor shopping
        new(
            Guid.Parse("10000000-0000-0000-0000-000000000008"),
            [
                new("Hiking Backpack 40L", 1),
                new("Insulated Camping Mug", 2),
                new("LED Camping Lantern", 2),
                new("Portable Solar Charger", 1),
                new("Compact Binoculars", 1)
            ])
    ];

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Starting Core development data seeding.");

        ValidateSeedData();

        await using var context =
            await contextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        var productIds = await SeedProductsAsync(
            context,
            cancellationToken);

        await SeedCartsAsync(
            context,
            productIds,
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation(
            "Core development data seeding completed.");
    }

    private async Task<Dictionary<string, Guid>> SeedProductsAsync(
        CoreDbContext context,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Seeding products.");

        var existingProducts = await context.Products
            .Select(product => new
            {
                product.Name,
                product.Id
            })
            .ToListAsync(cancellationToken);

        var productIds = existingProducts.ToDictionary(
            product => product.Name,
            product => product.Id,
            StringComparer.Ordinal);

        var newProducts = Products
            .Where(product => !productIds.ContainsKey(product.Name))
            .Select(product => new Product
            {
                Name = product.Name,
                Price = product.Price
            })
            .ToArray();

        if (newProducts.Length > 0)
        {
            await context.Products.AddRangeAsync(
                newProducts,
                cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            foreach (var product in newProducts)
            {
                productIds.Add(product.Name, product.Id);
            }
        }

        var result = new SeedResult(
            newProducts.Length,
            existingProducts.Count);

        logger.LogInformation(
            "Products seeded. {InsertedCount} inserted; " +
            "{ExistingCount} already existed.",
            result.Inserted,
            result.Existing);

        return productIds;
    }

    private async Task SeedCartsAsync(
        CoreDbContext context,
        IReadOnlyDictionary<string, Guid> productIds,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Seeding carts.");

        var existingCartIds = await context.Carts
            .Select(cart => cart.Id)
            .ToHashSetAsync(cancellationToken);

        var newCarts = Carts
            .Where(cart => !existingCartIds.Contains(cart.Id))
            .Select(cart => new Cart
            {
                Id = cart.Id,
                Items = cart.Items
                    .Select(item => new CartItem
                    {
                        Id = Guid.NewGuid(),
                        CartId = cart.Id,
                        ProductId = productIds[item.ProductName],
                        Quantity = item.Quantity
                    })
                    .ToList()
            })
            .ToArray();

        if (newCarts.Length > 0)
        {
            await context.Carts.AddRangeAsync(
                newCarts,
                cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
        }

        var result = new SeedResult(
            newCarts.Length,
            existingCartIds.Count);

        logger.LogInformation(
            "Carts seeded. {InsertedCount} inserted; " +
            "{ExistingCount} already existed.",
            result.Inserted,
            result.Existing);
    }

    private static void ValidateSeedData()
    {
        var duplicateProducts = Products
            .GroupBy(product => product.Name, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();

        if (duplicateProducts.Length > 0)
        {
            throw new InvalidOperationException(
                $"Duplicate product definitions: " +
                $"{string.Join(", ", duplicateProducts)}");
        }

        var duplicateCarts = Carts
            .GroupBy(cart => cart.Id)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();

        if (duplicateCarts.Length > 0)
        {
            throw new InvalidOperationException(
                $"Duplicate cart IDs: {string.Join(", ", duplicateCarts)}");
        }

        var productNames = Products
            .Select(product => product.Name)
            .ToHashSet(StringComparer.Ordinal);

        foreach (var product in Products)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new InvalidOperationException(
                    "Product names cannot be empty.");
            }

            if (product.Price < 0)
            {
                throw new InvalidOperationException(
                    $"Product '{product.Name}' has a negative price.");
            }
        }

        foreach (var cart in Carts)
        {
            foreach (var item in cart.Items)
            {
                if (!productNames.Contains(item.ProductName))
                {
                    throw new InvalidOperationException(
                        $"Cart '{cart.Id}' references unknown product " +
                        $"'{item.ProductName}'.");
                }

                if (item.Quantity <= 0)
                {
                    throw new InvalidOperationException(
                        $"Cart '{cart.Id}' has an invalid quantity " +
                        $"for '{item.ProductName}'.");
                }
            }
        }
    }
}
