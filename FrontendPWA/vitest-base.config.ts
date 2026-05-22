import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    environment: 'jsdom',
    globals: true,
    coverage: {
      provider: 'istanbul',
      all: false,
      exclude: [
        '**/node_modules/**',
        '**/*.spec.ts',
        '**/__tests__/**',
        'src/app/app.ts',
        'src/app/app.html',
        'src/app/app.routes.ts',
        'src/app/app.config.ts',
        'src/app/components/**',
        'src/app/pages/**',
        'src/app/core/models/**',
        'src/app/core/product.ts',
        'src/app/core/user.ts',
        'src/app/core/category.ts',
        'src/app/core/api.spec.ts',
        'src/server.ts',
        'src/main.ts',
        'src/main.server.ts',
      ],
      reporter: ['text', 'lcov'],
      thresholds: {
        lines: 90,
        branches: 80,
        functions: 90,
        statements: 90,
      },
    },
  },
});
