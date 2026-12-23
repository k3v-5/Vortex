import { useState } from 'react';
import type {
  CreateWorkOrderPayload,
  WorkOrderDetails,
  AddWorkOrderTaskPayload,
  AddWorkOrderPartPayload,
} from './types';

export const useWorkOrdersForms = (companyId: number) => {
  const [selectedStatus, setSelectedStatus] = useState<string>('ALL');
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const [createForm, setCreateForm] = useState<CreateWorkOrderPayload>({
    companyId,
    folio: '',
    orderType: 'PREVENTIVO',
    unitId: 0,
    unitEconomicNumber: '',
    workshopId: 0,
    workshopName: '',
    mileage: 45000,
    failureReported: '',
    comments: '',
    scheduledDate: new Date().toISOString().slice(0, 16),
    promisedDate: new Date(Date.now() + 172800000).toISOString().slice(0, 16),
  });

  const [selectedOrder, setSelectedOrder] = useState<WorkOrderDetails | null>(null);
  const [isActionLoading, setIsActionLoading] = useState(false);

  const [isAddTaskOpen, setIsAddTaskOpen] = useState(false);
  const [taskForm, setTaskForm] = useState<AddWorkOrderTaskPayload>({
    taskId: 1,
    taskName: '',
    mechanicId: undefined,
    mechanicName: '',
    estimatedHours: 2.5,
  });

  const [isAddPartOpen, setIsAddPartOpen] = useState(false);
  const [partForm, setPartForm] = useState<AddWorkOrderPartPayload>({
    partCode: '',
    description: '',
    quantity: 1,
    unitPrice: 500,
  });

  const resetCreateForm = () => {
    setCreateForm({
      companyId,
      folio: '',
      orderType: 'PREVENTIVO',
      unitId: 0,
      unitEconomicNumber: '',
      workshopId: 0,
      workshopName: '',
      mileage: 45000,
      failureReported: '',
      comments: '',
      scheduledDate: new Date().toISOString().slice(0, 16),
      promisedDate: new Date(Date.now() + 172800000).toISOString().slice(0, 16),
    });
  };

  const resetTaskForm = () => {
    setTaskForm({
      taskId: 1,
      taskName: '',
      mechanicId: undefined,
      mechanicName: '',
      estimatedHours: 2.5,
    });
  };

  const resetPartForm = () => {
    setPartForm({
      partCode: '',
      description: '',
      quantity: 1,
      unitPrice: 500,
    });
  };

  return {
    selectedStatus,
    setSelectedStatus,
    isCreateOpen,
    setIsCreateOpen,
    isSubmitting,
    setIsSubmitting,
    createForm,
    setCreateForm,
    resetCreateForm,
    selectedOrder,
    setSelectedOrder,
    isActionLoading,
    setIsActionLoading,
    isAddTaskOpen,
    setIsAddTaskOpen,
    taskForm,
    setTaskForm,
    resetTaskForm,
    isAddPartOpen,
    setIsAddPartOpen,
    partForm,
    setPartForm,
    resetPartForm,
  };
};

export type WorkOrdersFormsReturn = ReturnType<typeof useWorkOrdersForms>;
