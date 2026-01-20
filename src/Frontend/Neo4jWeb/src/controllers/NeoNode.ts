import type { Node } from '@neo4j-nvl/base'

export type NeoNode = Node & {
  labels: string[]

  properties?: Record<string, unknown>
}
