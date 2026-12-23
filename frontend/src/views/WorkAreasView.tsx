import React, { useState, useEffect, useCallback } from 'react';
import { Plus, RefreshCw, Edit2 } from 'lucide-react';
import { api, AreaTrabajo } from '../api/client';
import { CrudScreenDefinition } from '../types/modular-engine';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexSpinner,
  VortexErrorState,
  DynamicCrudModal,
  VortexDataTable,
 useVortexI18n, } from '../components/vortex';

interface WorkAreasViewProps {
  companyId: number;
}

const workAreaCrudDefinition: CrudScreenDefinition = {
  entityKey: 'areas-trabajo',
  title: 'Área de Trabajo',
  browserKey: 'areas-trabajo',
  apiEndpoint: '/api/v1/areas-trabajo',
  fields: [
    {
      name: 'nombre',
      label: 'Nombre del Área',
      type: 'text',
      required: true,
      placeholder: 'Ej. Mantenimiento Mecánico, Operaciones de Tráfico',
    },
    {
      name: 'descripcion',
      label: 'Descripción Funcional',
      type: 'textarea',
      placeholder: 'Responsabilidades y alcance departamental...',
    },
    {
      name: 'orden',
      label: 'Orden de Despliegue',
      type: 'number',
      placeholder: '1, 2, 3...',
    },
    {
      name: 'estatus',
      label: 'Estatus Operativo',
      type: 'select',
      options: [
        { label: 'ACTIVO', value: 'ACTIVO' },
        { label: 'INACTIVO', value: 'INACTIVO' },
      ],
    },
    {
      name: 'esParaVentas',
      label: '¿Área Comercial / Orientada a Ventas?',
      type: 'checkbox',
    },
  ],
};

export const WorkAreasView: React.FC<WorkAreasViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [areas, setAreas] = useState<AreaTrabajo[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingItem, setEditingItem] = useState<AreaTrabajo | null>(null);

  const fetchAreas = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const data = await api.getWorkAreas(companyId);
      setAreas(data);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to load work areas';
      setError(msg);
    } finally {
      setIsLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    fetchAreas();
  }, [fetchAreas]);

  const handleOpenCreate = () => {
    setEditingItem(null);
    setIsModalOpen(true);
  };

  const handleOpenEdit = (item: AreaTrabajo) => {
    setEditingItem(item);
    setIsModalOpen(true);
  };

  const handleSave = async (formData: Record<string, unknown>) => {
    if (editingItem) {
      await api.updateWorkArea(editingItem.id, {
        id: editingItem.id,
        nombre: String(formData.nombre),
        descripcion: formData.descripcion ? String(formData.descripcion) : undefined,
        orden: Number(formData.orden || 1),
        estatus: String(formData.estatus || 'ACTIVO'),
        esParaVentas: Boolean(formData.esParaVentas),
        idEmpresa: companyId,
      });
    } else {
      await api.createWorkArea({
        nombre: String(formData.nombre),
        descripcion: formData.descripcion ? String(formData.descripcion) : undefined,
        orden: Number(formData.orden || 1),
        estatus: String(formData.estatus || 'ACTIVO'),
        esParaVentas: Boolean(formData.esParaVentas),
        idEmpresa: companyId,
      });
    }
    await fetchAreas();
  };

  return (
    <div className="space-y-6 animate-in fade-in duration-200">
      <VortexBlockShell
        blockId="blk-work-areas"
        code="HR-02"
        title="Organizational Work Areas"
        subtitle="Departmental organization, operational hierarchy, and commercial division classification"
        businessRulesKey="Payroll.WorkArea"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-2">
            <VortexButton
              type="button"
              variant="secondary"
              size="sm"
              onClick={fetchAreas}
              loading={isLoading} disabled={isLoading}
              icon={RefreshCw}
            >
              Refresh
            </VortexButton>
            <VortexButton
              type="button"
              variant="primary"
              size="sm"
              onClick={handleOpenCreate}
              icon={Plus}
            >
              Nueva Área de Trabajo
            </VortexButton>
          </div>
        }
      />

      {error && (
        <VortexErrorState
          code="ERR-WORK-AREAS"
          title={t('Error al cargar')}
          message={error}
          onRetry={fetchAreas}
        />
      )}

      {isLoading && areas.length === 0 ? (
        <div
          className="flex flex-col items-center justify-center p-12 border rounded-xl"
          style={{ borderColor: tokens.borderDefault, backgroundColor: tokens.bgSurface }}
        >
          <VortexSpinner size="sm" />
          <span style={{ color: tokens.textSecondary }} className="mt-2 text-xs">
            Cargando áreas de trabajo...
          </span>
        </div>
      ) : (
        <VortexDataTable<AreaTrabajo>
          data={areas}
          emptyMessage="No hay áreas de trabajo registradas para esta empresa."
          columns={[
            {
              key: 'id',
              header: 'ID',
              render: (a) => (
                <span style={{ color: tokens.textSecondary }} className="font-mono font-bold text-xs">
                  {a.id}
                </span>
              ),
            },
            {
              key: 'nombre',
              header: 'Nombre de Área',
              render: (a) => (
                <span style={{ color: tokens.textPrimary }} className="font-semibold text-xs">
                  {a.nombre}
                </span>
              ),
            },
            {
              key: 'descripcion',
              header: 'Descripción',
              render: (a) => (
                <span style={{ color: tokens.textSecondary }} className="text-xs">
                  {a.descripcion || '-'}
                </span>
              ),
            },
            {
              key: 'orden',
              header: 'Orden',
              align: 'center',
              render: (a) => (
                <span style={{ color: tokens.textMuted }} className="text-xs font-mono">
                  {a.orden}
                </span>
              ),
            },
            {
              key: 'estatus',
              header: 'Estatus',
              align: 'center',
              render: (a) => (
                <VortexStatusBadge
                  status={a.estatus === 'ACTIVO' ? 'ACTIVE' : 'INACTIVE'}
                  labelOverride={a.estatus === 'ACTIVO' ? 'Activo' : 'Inactivo'}
                  size="sm"
                />
              ),
            },
            {
              key: 'esParaVentas',
              header: 'Comercial',
              align: 'center',
              render: (a) =>
                a.esParaVentas ? (
                  <span style={{ color: tokens.semanticOkText }} className="font-bold">
                    ✓ Sí
                  </span>
                ) : (
                  <span style={{ color: tokens.textMuted }}>
                    ✕ No
                  </span>
                ),
            },
            {
              key: 'actions',
              header: 'Acciones',
              align: 'right',
              render: (a) => (
                <VortexButton
                  type="button"
                  variant="ghost"
                  size="xs"
                  onClick={() => handleOpenEdit(a)}
                  icon={Edit2}
                >
                  
                  {t('Editar')}
                </VortexButton>
              ),
            },
          ]}
        />
      )}

      <DynamicCrudModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        definition={{
          ...workAreaCrudDefinition,
          title: editingItem ? `Editar Área: ${editingItem.nombre}` : 'Nueva Área de Trabajo',
        }}
        initialData={
          editingItem
            ? {
                nombre: editingItem.nombre,
                descripcion: editingItem.descripcion,
                orden: editingItem.orden,
                estatus: editingItem.estatus,
                esParaVentas: editingItem.esParaVentas,
              }
            : {
                nombre: '',
                descripcion: '',
                orden: areas.length + 1,
                estatus: 'ACTIVO',
                esParaVentas: false,
              }
        }
        onSubmit={handleSave}
        companyId={companyId}
      />
    </div>
  );
};
