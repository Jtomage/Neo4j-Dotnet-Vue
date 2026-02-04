import type { Node } from '@neo4j-nvl/base'
import type { NeoRelationship } from './NeoRelationships'

export type NeoNode = Node & {
  labels: string[]

  properties?: Record<string, unknown>
}

export const isNode = (entity: NeoNode | NeoRelationship): entity is NeoNode => {
  return 'labels' in entity
}
