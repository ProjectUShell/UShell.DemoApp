import React, { useMemo, useState } from 'react'
import { IDataSource } from 'ushell-modulebase'
import {
  applyCalendarChange,
  CalendarCategory,
  CalendarItem,
  DataSourceCalendar,
  Timeline,
  TimelineRow,
} from 'ushell-common-components'
import Section, { ValueView } from '../components/Section'
import { ShowcasePageProps } from '../widgets/ShowcaseWidget'

/** 'YYYY-MM-DD' of a day around today */
const day = (offset: number): string => {
  const d = new Date()
  const utc = new Date(Date.UTC(d.getFullYear(), d.getMonth(), d.getDate() + offset))
  return utc.toISOString().substring(0, 10)
}
const employees: TimelineRow[] = [
  { id: 1, title: 'Anna Adler', description: 'Lead', group: 'Payroll' },
  { id: 2, title: 'Bernd Berger', group: 'Payroll' },
  { id: 3, title: 'Clara Conrad', group: 'Customer service' },
  { id: 4, title: 'David Dietrich', group: 'Customer service' },
]
const kinds: CalendarCategory[] = [
  { value: 'vacation', label: 'Vacation', icon: 'sun' },
  { value: 'training', label: 'Training' },
  { value: 'illness', label: 'Illness' },
]
const initialAbsences: CalendarItem[] = [
  { id: 1, rowId: 1, title: 'Vacation', start: day(-6), end: day(3), category: 'vacation' },
  { id: 2, rowId: 1, title: 'Training', start: day(2), end: day(5), category: 'training' },
  { id: 3, rowId: 2, title: 'Ill', start: day(-2), end: day(0), category: 'illness' },
  { id: 4, rowId: 3, title: 'Vacation', start: day(6), end: day(14), category: 'vacation' },
  { id: 5, rowId: 4, title: 'Parental leave', start: day(-10), category: 'vacation' },
]

/** Todos of the todo module in a calendar, absences in a timeline. */
const CalendarPage: React.FC<ShowcasePageProps> = ({ host }) => {
  const todos: IDataSource | null = useMemo(() => host?.tryGetDataSource('TodoItem') ?? null, [host])
  const [absences, setAbsences] = useState(initialAbsences)
  const [last, setLast] = useState<object | null>(null)
  return (
    <>
      <h1 className='text-lg font-semibold'>Calendar & Timeline</h1>
      {todos ? (
        <Section
          title='Todos by due date'
          components={['DataSourceCalendar']}
          description='The records of the todo module. Moving a todo saves the new due date at once; a click opens the form. Todos without a due date are not shown.'
        >
          <div className='h-[36rem]'>
            <DataSourceCalendar
              dataSource={todos}
              dataSourceManager={host}
              startField='DueDate'
              categoryField='Priority'
              descriptionFields={['Notes', 'Done']}
              views={['month', 'week', 'agenda']}
              // the server does not accept them empty
              defaultValues={{ Priority: 2, Done: false, CreatedAt: `${day(0)}T00:00:00` }}
              formProps={{ exclude: ['CreatedAt'] }}
            />
          </div>
        </Section>
      ) : (
        <p className='text-sm'>The todo module is not available.</p>
      )}
      <Section
        title='Absences'
        components={['Timeline', 'applyCalendarChange']}
        description='Sample data in the browser. Drag bars to other days or persons, drag their edges, or mark free days. An entry without end goes on.'
      >
        <div className='h-80'>
          <Timeline
            rows={employees}
            rowHeader='Employee'
            items={absences}
            categories={kinds}
            markConflicts
            onChange={(c) => {
              setAbsences((all) => all.map((i) => (i.id == c.item.id ? applyCalendarChange(c) : i)))
              setLast({ title: c.item.title, start: c.start, end: c.end, rowId: c.rowId })
            }}
            onCreate={(slot) => {
              setAbsences((all) => [
                ...all,
                { id: Date.now(), title: 'Vacation', category: 'vacation', ...slot },
              ])
              setLast(slot)
            }}
          />
        </div>
        <ValueView value={last} />
      </Section>
    </>
  )
}

export default CalendarPage
