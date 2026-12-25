import { HttpError } from '@axiomframework/react-core';
import { toast } from '../ui/toast';

export async function handleConflictEror(error: HttpError) {
  let problem: { title?: string | null; detail?: string | null } | undefined;

  try {
    problem = await error.response.clone().json();
  } catch {}

  toast.add({
    timeout: 2_500,
    type: 'error',
    title: problem?.title ?? error.statusText ?? 'Conflict',
    description: problem?.detail ?? undefined,
  });
}
