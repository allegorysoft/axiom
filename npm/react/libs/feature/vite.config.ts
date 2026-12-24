/// <reference types='vitest' />
import * as path from 'path';
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import dts from 'unplugin-dts/vite';
import { viteStaticCopy } from 'vite-plugin-static-copy';

const declarationOptions = {
  tsconfigPath: path.join(import.meta.dirname, 'tsconfig.lib.json'),
  pathsToAliases: false,
  compilerOptions: {
    composite: false,
    paths: {
      '@axiomframework/react-core': [
        path.resolve(import.meta.dirname, '../../dist/libs/core/index.d.ts'),
      ],
      '@axiomframework/react-core/proxy': [
        path.resolve(
          import.meta.dirname,
          '../../dist/libs/core/proxy/index.d.ts',
        ),
      ],
      '@axiomframework/react-theme/components': [
        path.resolve(
          import.meta.dirname,
          '../../dist/libs/theme/components/index.d.ts',
        ),
      ],
    },
  },
};

export default defineConfig(() => ({
  root: import.meta.dirname,
  resolve: { tsconfigPaths: true },
  cacheDir: '../../node_modules/.vite/libs/feature',
  plugins: [
    react(),
    viteStaticCopy({ targets: [{ src: ['*.md', 'package.json'], dest: '.' }] }),
    dts({
      entryRoot: 'src',
      include: 'src/**/*.{js,jsx,ts,tsx}',
      ...declarationOptions,
    }),
    dts({
      entryRoot: 'config',
      include: 'config/**/*.{js,jsx,ts,tsx}',
      ...declarationOptions,
      outDirs: '../../dist/libs/feature/config',
    }),

    dts({
      entryRoot: 'proxy',
      include: 'proxy/**/*.ts',
      ...declarationOptions,
      outDirs: '../../dist/libs/feature/proxy',
    }),
  ],
  build: {
    target: 'esnext',
    outDir: '../../dist/libs/feature',
    emptyOutDir: true,
    lib: {
      entry: {
        index: 'src/index',
        'config/index': 'config/index',
        'proxy/index': 'proxy/index',
      },
      name: 'feature',
      formats: ['es' as const],
    },
    rolldownOptions: {
      external: [
        /^react$/,
        /^react-dom(\/.*)?$/,
        /^react\/jsx-runtime$/,
        /^@microsoft/,
        /^@axiomframework/,
        'react-router',
        '@hugeicons/react',
        '@hugeicons/core-free-icons',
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
}));
