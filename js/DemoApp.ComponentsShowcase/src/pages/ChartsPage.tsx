import React, { useState } from 'react'
import {
  AreaChart,
  BarChart,
  ChartPoint,
  LineChart,
  PieChart,
  StatTile,
} from 'ushell-common-components'
import Section, { ValueView } from '../components/Section'

// demo data (invented)
const months = [
  { month: '2026-01-01', life: 41200, car: 38500, household: 12100 },
  { month: '2026-02-01', life: 43800, car: 37200, household: 12900 },
  { month: '2026-03-01', life: 46100, car: 39900, household: 13400 },
  { month: '2026-04-01', life: 45300, car: 42600, household: 14800 },
  { month: '2026-05-01', life: 49700, car: 43100, household: 15200 },
  { month: '2026-06-01', life: 52400, car: 44800, household: 16900 },
]
const claims = [
  { status: 'Reported', count: 34 },
  { status: 'In review', count: 21 },
  { status: 'Accepted', count: 78 },
  { status: 'Rejected', count: 9 },
]
const agencies = [
  { agency: 'Hamburg', policies: 312 },
  { agency: 'Berlin', policies: 287 },
  { agency: 'Munich', policies: 254 },
  { agency: 'Cologne', policies: 198 },
  { agency: 'Leipzig', policies: 121 },
]
const products = [
  { key: 'life', label: 'Life' },
  { key: 'car', label: 'Car' },
  { key: 'household', label: 'Household' },
]
const eur = { type: 'currency' as const, currency: 'EUR' }
const month = {
  type: 'date' as const,
  formatOptions: { month: 'short' as const, year: '2-digit' as const },
}

const ChartsPage: React.FC = () => {
  const [point, setPoint] = useState<ChartPoint | null>(null)
  return (
    <>
      <Section
        title='Key figures'
        components={['StatTile']}
        description='A number with its change and trend.'
      >
        <div className='grid gap-3 sm:grid-cols-3'>
          <StatTile
            label='Premiums in June'
            value={114100}
            format={eur}
            delta={0.056}
            deltaLabel='vs. May'
            trend={months.map((m) => m.life + m.car + m.household)}
          />
          <StatTile
            label='Open claims'
            value={55}
            delta={0.1}
            upIsGood={false}
            deltaLabel='vs. May'
          />
          <StatTile label='Processing time' value={5400000} format={{ type: 'duration' }} />
        </div>
      </Section>
      <Section
        title='Development'
        components={['LineChart', 'AreaChart']}
        description='Click a legend entry to hide a series; the button on the right shows the values as a table.'
      >
        <div className='grid gap-6 md:grid-cols-2'>
          <LineChart
            title='Premiums by product'
            data={months}
            categoryKey='month'
            categoryLabel='Month'
            categoryFormat={month}
            series={products}
            format={eur}
          />
          <AreaChart
            title='Total premiums'
            stacked
            data={months}
            categoryKey='month'
            categoryLabel='Month'
            categoryFormat={month}
            series={products}
            format={eur}
          />
        </div>
      </Section>
      <Section
        title='Comparison and shares'
        components={['BarChart', 'PieChart']}
        description='Click a bar or slice to select it.'
      >
        <div className='grid gap-6 md:grid-cols-2'>
          <BarChart
            title='Policies by agency'
            orientation='horizontal'
            valueLabels
            valueAxis={false}
            grid={false}
            data={agencies}
            categoryKey='agency'
            series={[{ key: 'policies', label: 'Policies' }]}
            onSelect={setPoint}
          />
          <PieChart
            title='Claims by status'
            donut
            data={claims}
            categoryKey='status'
            valueKey='count'
            onSelect={setPoint}
          />
        </div>
        <ValueView value={point} />
      </Section>
    </>
  )
}

export default ChartsPage
