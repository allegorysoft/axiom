/// <reference types='vitest' />
import * as path from 'path';
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import dts from 'unplugin-dts/vite';
import { viteStaticCopy } from 'vite-plugin-static-copy';

export default defineConfig(() => ({
  root: import.meta.dirname,
  resolve: { tsconfigPaths: true },
  cacheDir: '../../node_modules/.vite/libs/shared',
  plugins: [
    react(),
    viteStaticCopy({ targets: [{ src: ['*.md', 'package.json'], dest: '.' }] }),
    dts({
      entryRoot: 'src',
      tsconfigPath: path.join(import.meta.dirname, 'tsconfig.lib.json'),
      compilerOptions: {
        paths: {
          '@axiomframework/react-core': [
            path.resolve(
              import.meta.dirname,
              '../../dist/libs/core/index.d.ts',
            ),
          ],
        },
      },
      pathsToAliases: false,
    }),
  ],
  build: {
    target: 'esnext',
    outDir: '../../dist/libs/shared',
    emptyOutDir: true,
    lib: {
      entry: {
        index: 'src/index',
      },
      name: 'shared',
      formats: ['es' as const],
    },
    rolldownOptions: {
      external: ['zod', '@axiomframework/react-core'],
      output: {
        preserveModules: true,
        preserveModulesRoot: path.join(import.meta.dirname, 'src'),
      },
      treeshake: {
        moduleSideEffects: false,
      },
    },
  },
}));
