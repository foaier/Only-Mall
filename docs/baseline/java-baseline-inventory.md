# Java 基线清单

## 基本信息

| 项目 | 值 |
| --- | --- |
| 源目录 | $javaRoot |
| 分支 | $branch |
| 基线 commit | $commit |
| Java 源文件 | 524 |
| Java 代码行数 | 68627 |
| XML 文件 | 114 |
| XML 行数 | 22871 |
| MySQL 表 | 76 |
| Controller 路由记录 | 246 |
| 测试注解数量 | 9 |
| 自定义 DAO XML | 28 |
| Java 运行时 | Java 21.0.11 已安装，项目源码目标为 Java 17 |
| Maven | 当前环境未找到 mvn，仓库也没有 mvnw.cmd |

## 应用边界

| Java 模块 | 应用或职责 | 端口 |
| --- | --- | ---: |
| mall-admin | 后台管理 API | 8080 |
| mall-search | Elasticsearch 搜索 API | 8081 |
| mall-demo | 示例 API | 8082 |
| mall-portal | 前台商城 API | 8085 |
| mall-common | 公共响应、异常、日志和 Redis 基础能力 | |
| mall-mbg | MyBatis 生成模型和 Mapper | |
| mall-security | JWT、认证、动态资源权限和 Redis 配置 | |

## 外部依赖

- MySQL
- Redis
- MongoDB
- RabbitMQ
- Elasticsearch 7.17
- IK 分词插件
- MinIO
- 阿里云 OSS
- 支付宝沙箱
- Logstash、Elasticsearch 和 Kibana
- Docker Compose

## 已确认的严格兼容点

- 核心接口约 233 个，包含 Demo 约 246 个
- 返回结构使用 code、message 和 data
- 分页结构使用 pageNum、pageSize、	otalPage、	otal 和 list
- Admin 和 Portal 使用不同 JWT secret
- JWT 使用 HS512，并包含 sub、created 和 xp
- Java 源码把 JWT xp 按毫秒写入，需要建立 .NET 兼容验证
- Redis 对对象使用 Jackson 类型信息序列化
- RabbitMQ 当前未显式配置 JSON 消息转换器，需要抓取真实消息
- Portal 使用 MongoDB 保存收藏、品牌关注和浏览历史
- Search 使用 Elasticsearch 的 IK 分词、相关度、排序和聚合
- Portal 使用 RabbitMQ TTL 和死信队列取消超时订单
- Java 源码中的超时扫描任务目前被注释

## 当前阻塞

1. 当前环境没有 Maven，无法完成 Java 编译和测试基线。
2. 支付宝、OSS、RabbitMQ、Elasticsearch 和 MongoDB 的可用测试配置尚未确认。
3. 需要在 Java 可运行环境中抓取 JWT、Redis 和 RabbitMQ 的真实协议样本。
4. mall-admin 和 mall-portal 的完整接口请求样本需要继续从 Controller 和 Postman 补齐。

## 下一步

- [ ] 准备 Java 17 和 Maven
- [ ] 恢复 MySQL、Redis、MongoDB、RabbitMQ、Elasticsearch 和 MinIO 环境
- [ ] 执行 Java 基线编译和测试
- [ ] 完成接口请求和响应快照
- [ ] 完成 Redis 和 RabbitMQ 协议抓取
- [ ] 通过迁移计划中的 G01


