import { Product } from '../../../../core/product';

describe('Product Model', () => {
  const mockProduct: Product = {
    id: 1,
    name: 'Test Product',
    price: 99.99,
    category: 'Electronics'
  };

  it('should create a valid product', () => {
    expect(mockProduct.id).toBe(1);
    expect(mockProduct.name).toBe('Test Product');
    expect(mockProduct.price).toBe(99.99);
    expect(mockProduct.category).toBe('Electronics');
  });

  it('should have required properties', () => {
    expect(mockProduct).toHaveProperty('id');
    expect(mockProduct).toHaveProperty('name');
    expect(mockProduct).toHaveProperty('price');
    expect(mockProduct).toHaveProperty('category');
  });

  it('should validate product name is not empty', () => {
    expect(mockProduct.name.trim().length).toBeGreaterThan(0);
  });

  it('should validate price is positive', () => {
    expect(mockProduct.price).toBeGreaterThan(0);
  });

  it('should validate category is not empty', () => {
    expect(mockProduct.category.trim().length).toBeGreaterThan(0);
  });
});
