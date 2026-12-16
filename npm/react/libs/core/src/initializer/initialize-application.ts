import type { ApplicationInitializer } from './initializer';
import { isDevMode } from '../utils/is-dev-mode';
import { getInitializers } from './registry';
import { runInitializers } from './run';

type AxiomApplicationOptions = {
  initializers?: ApplicationInitializer[];
};

export async function initializeApplication(
  options?: AxiomApplicationOptions,
): Promise<void> {
  if (isDevMode()) {
    console.debug('[Axiom] Application initialization started.');
  }

  try {
    const initializers = [
      ...getInitializers(),
      ...(options?.initializers ?? []),
    ];

    if (initializers.length > 0) {
      await runInitializers(initializers);
    }

    if (isDevMode()) {
      console.debug(`[Axiom] Application initialized successfully.`);
    }
  } catch (error) {
    if (isDevMode()) {
      console.error('[Axiom] Application initialization failed.');
    }
  }
}
