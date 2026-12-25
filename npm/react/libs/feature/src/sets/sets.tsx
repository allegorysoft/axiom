import { useEffect, useState } from 'react';
import { HugeiconsIcon } from '@hugeicons/react';
import { PlusIcon } from '@hugeicons/core-free-icons';

import { createKiotaAdapter, useTranslation } from '@axiomframework/react-core';
import {
  AxiomDeleteAlertDialog,
  AxiomDataTable,
  axiomDataTableFeatures,
  Button,
  toast,
} from '@axiomframework/react-theme/components';
import {
  type FeatureSetDto,
  createApiClient,
} from '@axiomframework/react-feature-management/proxy';

import { createFeatureSetColumns } from './set-columns';
import { FeatureSetDialog } from './set-dialog';

export function Component() {
  const t = useTranslation();
  const [sets, setSets] = useState<FeatureSetDto[]>([]);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingSet, setEditingSet] = useState<FeatureSetDto | null>(null);
  const [deletingSet, setDeletingSet] = useState<FeatureSetDto | null>(null);

  function loadSets() {
    fetchFeatureSets()
      .then((response) => setSets(response ?? []))
      .catch(() => {});
  }

  function openCreateDialog() {
    setEditingSet(null);
    setDialogOpen(true);
  }

  function openEditDialog(set: FeatureSetDto) {
    setEditingSet(set);
    setDialogOpen(true);
  }

  function openDeleteDialog(set: FeatureSetDto) {
    setDeletingSet(set);
  }

  async function confirmDelete() {
    if (!deletingSet?.id) {
      return;
    }

    await deleteFeatureSet(deletingSet.id);
    toast.add({
      type: 'success',
      title: t('AxiomBase:Success'),
      description: t('AxiomBase:DeletedSuccessfully'),
    });
    loadSets();
  }

  useEffect(() => {
    loadSets();
  }, []);

  const columns = createFeatureSetColumns(openEditDialog, openDeleteDialog);

  return (
    <>
      <div className="mb-3 flex justify-end"></div>

      <AxiomDataTable<FeatureSetDto>
        pageTitle={t('AxiomFeature:Sets')}
        features={axiomDataTableFeatures}
        columns={columns}
        data={sets}
        columnResizing={true}
        paginationOptions={{ showNavigationButtons: true }}
        toolbar={
          <Button variant="outline" onClick={openCreateDialog}>
            <HugeiconsIcon icon={PlusIcon} />
            {t('AxiomBase:Create')}
          </Button>
        }
      />

      <FeatureSetDialog
        open={dialogOpen}
        featureSet={editingSet}
        onOpenChange={setDialogOpen}
        onSaved={loadSets}
      />

      <AxiomDeleteAlertDialog
        open={deletingSet !== null}
        name={deletingSet?.name}
        onOpenChange={(open: boolean) => {
          if (!open) {
            setDeletingSet(null);
          }
        }}
        onDelete={confirmDelete}
      />
    </>
  );
}

let client: ReturnType<typeof createApiClient> | undefined;
function getClient() {
  return (client ??= createApiClient(createKiotaAdapter('Feature')));
}

function fetchFeatureSets() {
  return getClient().api.featureManagement.sets.get();
}

function deleteFeatureSet(id: string) {
  return getClient().api.featureManagement.sets.byId(id).delete();
}
