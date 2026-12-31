import { lazy, Suspense, useEffect, useState } from 'react';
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

const identifierName = 'F';
const FeaturesDialog = lazy(() =>
  import('../feature/feature-dialog').then((c) => ({
    default: c.FeaturesDialog,
  })),
);
const FeatureSetDialog = lazy(() => import('./set-dialog'));
const MoveAssigmentsDialog = lazy(() => import('./move-assigments-dialog'));

export function Component() {
  const t = useTranslation();
  const [sets, setSets] = useState<FeatureSetDto[]>([]);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingSet, setEditingSet] = useState<FeatureSetDto | null>(null);
  const [featureSet, setFeatureSet] = useState<FeatureSetDto | null>(null);
  const [mDialogOpen, setMdialogOpen] = useState(false);
  const [moveAssigments, setMoveAssigments] = useState<FeatureSetDto | null>(
    null,
  );
  const [deletingSet, setDeletingSet] = useState<FeatureSetDto | null>(null);

  function loadSets() {
    fetchFeatureSets().then((response) => setSets(response ?? []));
  }

  function openCreateDialog() {
    setEditingSet(null);
    setDialogOpen(true);
  }

  function openEditDialog(set: FeatureSetDto) {
    setEditingSet(set);
    setDialogOpen(true);
  }

  function openFeaturesDialog(set: FeatureSetDto) {
    setFeatureSet(set);
  }

  function openMoveAssigmentsDialog(set: FeatureSetDto) {
    setMoveAssigments(set);
    setMdialogOpen(true);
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

  const columns = createFeatureSetColumns(
    openEditDialog,
    openFeaturesDialog,
    openMoveAssigmentsDialog,
    openDeleteDialog,
  );

  return (
    <>
      <div className="mb-3 flex justify-end"></div>

      <div className="mx-auto w-full max-w-7xl">
        <AxiomDataTable<FeatureSetDto>
          pageTitle={t('Axiom.Feature:Sets')}
          features={axiomDataTableFeatures}
          columns={columns}
          data={sets}
          columnResizing={true}
          showColumnVisibilitySettings={false}
          paginationOptions={{ showNavigationButtons: true }}
          toolbar={
            <Button variant="outline" onClick={openCreateDialog}>
              <HugeiconsIcon icon={PlusIcon} />
              {t('AxiomBase:Create')}
            </Button>
          }
        />
      </div>

      <Suspense fallback={null}>
        <FeatureSetDialog
          open={dialogOpen}
          featureSet={editingSet}
          onOpenChange={setDialogOpen}
          onSaved={loadSets}
        />
      </Suspense>

      {featureSet?.id && (
        <Suspense fallback={null}>
          <FeaturesDialog
            open={featureSet !== null}
            onOpenChange={(open: boolean) => {
              if (!open) {
                setFeatureSet(null);
              }
            }}
            identifierTitle={featureSet.name!}
            identifierName={identifierName}
            identifierKey={featureSet.id}
          />
        </Suspense>
      )}

      <Suspense fallback={null}>
        <MoveAssigmentsDialog
          open={mDialogOpen}
          featureSet={moveAssigments}
          onOpenChange={setMdialogOpen}
          onSaved={loadSets}
        />
      </Suspense>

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

function fetchFeatureSets() {
  client ??= createApiClient(createKiotaAdapter('Feature'));
  return client.api.featureManagement.sets.get();
}
function deleteFeatureSet(id: string) {
  client ??= createApiClient(createKiotaAdapter('Feature'));
  return client.api.featureManagement.sets.byId(id).delete();
}
