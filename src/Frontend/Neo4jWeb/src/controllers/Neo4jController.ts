import NVL, { type NvlOptions } from '@neo4j-nvl/base'
import type { NeoNode } from './NeoNode'
import type { NeoRelationship } from './NeoRelationships'

export class Neo4jController {

    private _nvl: NVL;
    
    public constructor(nvl: NVL) {
        this._nvl = nvl;
    }

    public insertNode(node: NeoNode) {
        this._nvl.addAndUpdateElementsInGraph([node]);
    }

    public insertRelationship(relationship: NeoRelationship) {
        this._nvl.addAndUpdateElementsInGraph([], [relationship]);
    }
}
