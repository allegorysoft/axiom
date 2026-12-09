/// <reference types='vitest' />
import * as path from 'path';
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import dts from 'unplugin-dts/vite';
import { viteStaticCopy } from 'vite-plugin-static-copy';

export default defineConfig(() => ({
  root: import.meta.dirname,
  resolve: { tsconfigPaths: true },
  cacheDir: '../../node_modules/.vite/libs/core',
  plugins: [
    react(),
    viteStaticCopy({ targets: [{ src: ['*.md', 'package.json'], dest: '.' }] }),
    dts({
      entryRoot: 'src',
      include: 'src/**/*.{js,jsx,ts,tsx}',
      tsconfigPath: path.join(import.meta.dirname, 'tsconfig.lib.json'),
      pathsToAliases: false,
    }),
    dts({
      entryRoot: 'proxy',
      include: 'proxy/**/*.{ts}',
      tsconfigPath: path.join(import.meta.dirname, 'tsconfig.lib.json'),
      pathsToAliases: false,
      outDirs: '../../dist/libs/core/proxy',
    }),
  ],
  build: {
    target: 'esnext',
    outDir: '../../dist/libs/core',
    emptyOutDir: true,
    lib: {
      entry: {
        index: 'src/index',
        'proxy/index': 'proxy/index',
      },
      name: 'core',
      formats: ['es' as const],
    },
    rolldownOptions: {
      external: [
        'react',
        /^react-dom(\/.*)?$/,
        /^react\/jsx-runtime$/,
        /^@microsoft/,
        // '@microsoft/kiota-abstractions',
        // '@microsoft/kiota-http-fetchlibrary',
        // '@microsoft/kiota-http-serialization-form',
        // '@microsoft/kiota-http-serialization-json',
        // '@microsoft/kiota-http-serialization-multipart',
        // '@microsoft/kiota-http-serialization-text',
      ],
      output: {
        preserveModules: true,
        preserveModulesRoot: path.join(import.meta.dirname, 'src'),
      },
      treeshake: {
        moduleSideEffects: false,
      },
    },
  },
  test: {
    name: 'core',
    environment: 'node',
    globals: false,
    include: ['src/**/*.{test,spec}.{ts,tsx}'],
    watch: false,
  },
}));
