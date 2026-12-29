import { HttpError, localizerStore } from '@axiomframework/react-core';
import { toast } from '../ui/toast';

export async function handleConflictEror(error: HttpError) {
  let problem: { title?: string | null; detail?: string | null } | undefined;

  try {
    problem = await error.response.clone().json();
  } catch {}

  let title = problem?.title;
  if (title) {
    title = localizerStore.localize(title);
  } else {
    title = error.statusText ?? 'Conflict';
  }

  toast.add({
    type: 'error',
    title,
    description: problem?.detail ?? undefined,
  });
}
