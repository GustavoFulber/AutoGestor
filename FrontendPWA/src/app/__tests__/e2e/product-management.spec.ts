import { test, expect } from '@playwright/test';

test.describe('Product Management E2E', () => {
  test.beforeEach(async ({ page }) => {
    // Navigate to the application
    await page.goto('http://localhost:4200');
  });

  test('should display products page', async ({ page }) => {
    // Navigate to products
    await page.click('a[href="/products"]');
    
    // Wait for page to load
    await page.waitForLoadState('networkidle');
    
    // Verify page title
    await expect(page.locator('h1')).toContainText('Products');
    
    // Verify products are displayed
    await expect(page.locator('.product-list')).toBeVisible();
  });

  test('should create a new product', async ({ page }) => {
    // Navigate to products
    await page.click('a[href="/products"]');
    await page.waitForLoadState('networkidle');
    
    // Click add product button
    await page.click('button:has-text("Add Product")');
    
    // Fill product form
    await page.fill('input[name="name"]', 'Test Product');
    await page.fill('input[name="price"]', '99.99');
    await page.fill('input[name="category"]', 'Test Category');
    
    // Submit form
    await page.click('button[type="submit"]');
    
    // Verify product was created
    await expect(page.locator('text=Test Product')).toBeVisible();
  });

  test('should delete a product', async ({ page }) => {
    // Navigate to products
    await page.click('a[href="/products"]');
    await page.waitForLoadState('networkidle');
    
    // Find and click delete button for first product
    await page.click('.product-list .delete-button:first-child');
    
    // Confirm deletion
    await page.click('button:has-text("Confirm")');
    
    // Verify product was deleted
    await expect(page.locator('text=Test Product')).not.toBeVisible();
  });

  test('should navigate between pages', async ({ page }) => {
    // Test navigation to products
    await page.click('a[href="/products"]');
    await expect(page.locator('h1')).toContainText('Products');
    
    // Test navigation to users
    await page.click('a[href="/users"]');
    await expect(page.locator('h1')).toContainText('Users');
    
    // Test navigation back to products
    await page.click('a[href="/products"]');
    await expect(page.locator('h1')).toContainText('Products');
  });

  test('should handle API errors gracefully', async ({ page }) => {
    // Mock API error
    await page.route('**/api/products', route => {
      route.fulfill({
        status: 500,
        contentType: 'application/json',
        body: JSON.stringify({ error: 'Internal Server Error' })
      });
    });
    
    // Navigate to products
    await page.click('a[href="/products"]');
    await page.waitForLoadState('networkidle');
    
    // Verify error message is displayed
    await expect(page.locator('.error-message')).toBeVisible();
  });
});
