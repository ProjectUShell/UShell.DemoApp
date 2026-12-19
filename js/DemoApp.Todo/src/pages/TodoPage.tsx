import React, { useCallback, useEffect, useState } from 'react'
import { IDataSource } from 'ushell-modulebase'
import type { LogicalExpression } from 'fusefx-repositorycontract'
import {
  DropdownSelect,
  FieldOperators,
  InputField,
  LoadingScreen,
  showDialog2,
  showNotification,
} from 'ushell-common-components'
import { ITodoService, TodoSummary } from '../services/TodoService'

export type TodoFilter = 'open' | 'done' | 'all'

interface TodoItem {
  id: number
  title: string
  notes: string
  priority: number
  dueDate: string | null
  done: boolean
  createdAt: string
}

const priorities: { label: string; value: number }[] = [
  { label: 'Low', value: 1 },
  { label: 'Normal', value: 2 },
  { label: 'High', value: 3 },
]

const filterOptions: { label: string; value: TodoFilter }[] = [
  { label: 'Open', value: 'open' },
  { label: 'Done', value: 'done' },
  { label: 'All', value: 'all' },
]

function buildFilter(filter: TodoFilter): LogicalExpression | undefined {
  if (filter == 'all') return undefined
  return {
    matchAll: true,
    negate: false,
    subTree: [],
    predicates: [{ fieldName: 'Done', operator: FieldOperators.Equal, valueSerialized: filter == 'done' ? 'true' : 'false' }],
  }
}

/** FUSE returns camelCase or PascalCase depending on the serializer - read both */
function normalize(r: any): TodoItem {
  const v = (name: string) => (name in r ? r[name] : r[name.charAt(0).toUpperCase() + name.slice(1)])
  return {
    id: v('id'),
    title: v('title') ?? '',
    notes: v('notes') ?? '',
    priority: v('priority') ?? 2,
    dueDate: v('dueDate') ?? null,
    done: !!v('done'),
    createdAt: v('createdAt'),
  }
}

function isOverdue(item: TodoItem): boolean {
  if (item.done || !item.dueDate) return false
  const due = new Date(item.dueDate)
  const today = new Date()
  today.setHours(0, 0, 0, 0)
  return due < today
}

const TodoPage: React.FC<{
  dataSource: IDataSource
  service: ITodoService
  filter: TodoFilter
  onFilterChange: (filter: TodoFilter) => void
  onOpenTable?: () => void
}> = ({ dataSource, service, filter, onFilterChange, onOpenTable }) => {
  const [items, setItems] = useState<TodoItem[] | null>(null)
  const [summary, setSummary] = useState<TodoSummary | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [newTitle, setNewTitle] = useState('')
  const [newPriority, setNewPriority] = useState(2)
  const [newDueDate, setNewDueDate] = useState<string | null>(null)
  const [resetTrigger, setResetTrigger] = useState(0)

  const reload = useCallback(async () => {
    try {
      const [list, s] = await Promise.all([
        dataSource.getRecords(buildFilter(filter), { pageNumber: 1, pageSize: 500 }, [
          { fieldName: 'Done', descending: false },
          { fieldName: 'Priority', descending: true },
          { fieldName: 'Id', descending: false },
        ]),
        service.getSummary(),
      ])
      setItems((list?.page ?? []).map(normalize))
      setSummary(s)
      setError(null)
    } catch (err: any) {
      setError(err?.message ?? String(err))
    }
  }, [dataSource, service, filter])

  useEffect(() => {
    reload()
  }, [reload])

  async function run(action: () => Promise<any>, successMessage?: string) {
    try {
      await action()
      if (successMessage) showNotification(successMessage, 'Success')
    } catch (err: any) {
      showNotification(err?.message ?? String(err), 'Error')
    }
    await reload()
  }

  function addItem() {
    const title = newTitle.trim()
    if (!title) return
    // built explicitly instead of 'dataSource.entityFactoryMethod()': the factory fills non-nullable
    // DateTime fields with '' (CreatedAt), which the server cannot deserialize (finding F-19);
    // Id and CreatedAt are assigned by the database
    const entity: any = { Title: title, Notes: '', Priority: newPriority, DueDate: newDueDate || null, Done: false }
    run(async () => {
      // the FUSE datasource returns the stored entity, or nothing when the server answered with a fault
      const stored = await dataSource.entityInsertMethod(entity)
      if (!stored) throw new Error(`'${title}' could not be saved`)
    }, `'${title}' added`)
    setNewTitle('')
    setNewDueDate(null)
    setResetTrigger((t) => t + 1)
  }

  function toggleDone(item: TodoItem) {
    run(() => dataSource.entityUpdateMethod(toEntity({ ...item, done: !item.done }) as any))
  }

  function deleteItem(item: TodoItem) {
    showDialog2('Delete task?', ['Cancel', 'Ok'], <div className='p-2'>{item.title}</div>, (r: string) => {
      if (r == 'Ok') run(() => dataSource.entityDeleteMethod([toEntity(item)]), 'Task deleted')
    })
  }

  return (
    <div className='flex h-full w-full flex-col overflow-hidden'>
      <div className='flex flex-wrap items-center gap-4 border-b border-gray-300 p-3 dark:border-gray-600'>
        <h1 className='m-0 text-lg font-semibold'>My Tasks</h1>
        {summary && (
          <div className='flex gap-3 text-sm'>
            <span>{summary.open} open</span>
            <span>{summary.done} done</span>
            <span className={summary.overdue > 0 ? 'font-semibold text-red-600' : ''}>{summary.overdue} overdue</span>
          </div>
        )}
        <div className='ml-auto flex items-center gap-2'>
          <div className='w-32'>
            <DropdownSelect
              options={filterOptions}
              initialOption={filterOptions.find((o) => o.value == filter)}
              onOptionSet={(o) => o && onFilterChange(o.value)}
            />
          </div>
          <TodoButton onClick={() => run(() => service.completeAll(), 'All tasks completed')}>Complete all</TodoButton>
          <TodoButton onClick={() => run(() => service.deleteCompleted(), 'Completed tasks deleted')}>Delete completed</TodoButton>
          {onOpenTable && <TodoButton onClick={onOpenTable}>Open as table</TodoButton>}
        </div>
      </div>

      <div className='flex flex-wrap items-end gap-2 border-b border-gray-300 p-3 dark:border-gray-600'>
        <div className='min-w-64 flex-1'>
          <InputField
            key={`title-${resetTrigger}`}
            label='New task'
            inputType='string'
            placeholder='What needs to be done?'
            initialValue=''
            onValueChange={(v) => setNewTitle(v ?? '')}
          />
        </div>
        <div className='w-32'>
          <label className='mb-2 block text-xs font-medium'>Priority</label>
          <DropdownSelect
            options={priorities}
            initialOption={priorities.find((p) => p.value == newPriority)}
            onOptionSet={(o) => o && setNewPriority(o.value)}
          />
        </div>
        <div className='w-44'>
          <InputField
            key={`due-${resetTrigger}`}
            label='Due'
            inputType='DateTime'
            initialValue={null}
            onValueChange={(v) => setNewDueDate(v)}
          />
        </div>
        <TodoButton onClick={addItem} primary>
          Add
        </TodoButton>
      </div>

      <div className='flex-1 overflow-auto p-3'>
        {error && <div className='mb-2 rounded border border-red-400 p-2 text-sm text-red-600'>{error}</div>}
        {!items && !error && <LoadingScreen message='Loading tasks...' />}
        {items && items.length == 0 && <div className='p-4 text-sm opacity-70'>No tasks.</div>}
        <ul className='m-0 flex list-none flex-col gap-1 p-0'>
          {items?.map((item) => (
            <li
              key={item.id}
              className='flex items-center gap-3 rounded border border-gray-200 px-3 py-2 dark:border-gray-700'
            >
              <input type='checkbox' checked={item.done} onChange={() => toggleDone(item)} className='h-4 w-4' />
              <div className='flex flex-1 flex-col'>
                <span className={item.done ? 'line-through opacity-60' : ''}>{item.title}</span>
                {item.notes && <span className='text-xs opacity-60'>{item.notes}</span>}
              </div>
              <span className='text-xs opacity-70'>{priorities.find((p) => p.value == item.priority)?.label}</span>
              {item.dueDate && (
                <span className={'text-xs ' + (isOverdue(item) ? 'font-semibold text-red-600' : 'opacity-70')}>
                  {new Date(item.dueDate).toLocaleDateString()}
                </span>
              )}
              <button
                className='rounded px-2 text-sm opacity-60 hover:bg-black/5 hover:opacity-100 dark:hover:bg-white/10'
                title='Delete'
                onClick={() => deleteItem(item)}
              >
                ✕
              </button>
            </li>
          ))}
        </ul>
      </div>
    </div>
  )
}

function toEntity(item: TodoItem): any {
  return {
    Id: item.id,
    Title: item.title,
    Notes: item.notes,
    Priority: item.priority,
    DueDate: item.dueDate,
    Done: item.done,
    CreatedAt: item.createdAt,
  }
}

const TodoButton: React.FC<{ onClick: () => void; primary?: boolean; children: React.ReactNode }> = ({
  onClick,
  primary,
  children,
}) => (
  <button
    className={
      'rounded border px-3 py-1 text-sm ' +
      (primary
        ? 'border-blue-600 bg-blue-600 text-white hover:bg-blue-700'
        : 'border-gray-400 hover:bg-black/5 dark:border-gray-500 dark:hover:bg-white/10')
    }
    onClick={onClick}
  >
    {children}
  </button>
)

export default TodoPage
