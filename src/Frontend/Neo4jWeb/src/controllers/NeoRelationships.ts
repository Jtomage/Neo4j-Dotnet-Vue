import type { Relationship } from "@neo4j-nvl/base";

export type NeoRelationship = Relationship & {
    labels: string[]

    properties?: Record<string, unknown> 
}